using NUnit.Framework;
namespace GTFOBalance.Tests;

public class SharedLobbyTests
{
    SharedLobby owner=null!, a=null!, b=null!;
    int[] values=null!;
    int[] min=new int[SharedLobby.N], max=Enumerable.Repeat(200,SharedLobby.N).ToArray();
    byte[] Snapshot()=>owner.Encode(new byte[]{1});
    static byte[] Edit(SharedLobby peer,params (int i,int n)[] edits){
        var v=new int[SharedLobby.N];var changed=new bool[SharedLobby.N];
        foreach(var (i,n) in edits){v[i]=n;changed[i]=true;}
        return peer.Edit(v,changed);
    }
    bool Receive(byte[] data)=>owner.Merge(data,values,min,max,true);
    [SetUp] public void Init(){
        values=Enumerable.Repeat(100,SharedLobby.N).ToArray();
        owner=new(); owner.Reset(100);owner.Switch();
        a=new(); b=new();Assert.That(a.ReadHeader(Snapshot()));Assert.That(b.ReadHeader(Snapshot()));
    }
    [Test] public void FirstAcceptedWinsOnlyConflictingSlider(){
        var x=Edit(a,(0,125));var y=Edit(b,(0,150),(2,115));
        Assert.That(Receive(x));Assert.That(Receive(y));
        Assert.That(values[0],Is.EqualTo(125));Assert.That(values[2],Is.EqualTo(115));
        Assert.That(Receive(x),Is.False);
        b.ReadHeader(Snapshot()); Assert.That(Receive(Edit(b,(0,150))));
    }
    [Test] public void WithdrawPermission(){
        var old=Edit(b,(1,0));owner.Switch();Assert.That(Receive(old),Is.False);
        owner.Switch(); Assert.That(Receive(old),Is.False);
    }
    [Test] public void IndependentEdits(){
        var x=Edit(a,(1,150)); var y=Edit(b,(0,105));
        Assert.That(Receive(y));Assert.That(Receive(x));Assert.That(values[0],Is.EqualTo(105));
    }
    [Test] public void InvalidRequestsAreAtomic(){
        foreach(var bad in new[]{Edit(a,(0,110),(1,201)),Edit(b,(1,101)),new byte[200],new byte[10],new byte[0]}){
            Assert.That(Receive(bad),Is.False);
        }
        Assert.That(values,Is.All.EqualTo(100));
    }
    [Test] public void RejectReorderedAndPreviousSession(){
        var old=Snapshot();var edit=Edit(b,(5,105));
        Assert.That(Receive(edit));Assert.That(a.ReadHeader(Snapshot()));
        Assert.That(a.ReadHeader(old),Is.False);
        owner.Reset(200);owner.Switch();Assert.That(Receive(edit),Is.False);
    }
    [Test] public void DefaultIsHostOnly(){
        owner.Reset(1000);a.ReadHeader(Snapshot());Assert.That(a.Shared,Is.False);
        var edit=Edit(a,(6,0));
        Assert.That(Receive(edit),Is.False);Assert.That(owner.Merge(edit,values,min,max,false));
    }

    [Test] public void AdvancedSettingsFollowHostPermissions(){
        int last=SharedLobby.N-1;
        Assert.That(Receive(Edit(a,(14,125),(last,75))));
        Assert.That(values[14],Is.EqualTo(125));
        Assert.That(values[last],Is.EqualTo(75));
        Assert.That(b.ReadHeader(Snapshot()));
        Assert.That(b.Stamps[last],Is.EqualTo(owner.Revision));
        owner.Switch();
        Assert.That(Receive(Edit(b,(last,100))),Is.False);
    }
}
