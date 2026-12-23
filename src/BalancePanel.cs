using BepInEx.Configuration;

using GameData;
using HarmonyLib;
using SNetwork;
using UnityEngine;
using Input = UnityEngine.Input;

namespace GTFOBalance;

[HarmonyPatch(typeof(CellMenu.CM_PageBase), "UpdateButtonPress")]
internal static class MenuInputGuard
{
    [HarmonyPrefix] static bool Prefix() => !BalancePanel.Block;
}
[HarmonyPatch(typeof(PlayerChatManager), "UpdateTextChatInput")]
internal static class MenuChatGuard
{
    [HarmonyPrefix] static bool Prefix() => !BalancePanel.Block;
}

internal static class BalancePanel
{
    static readonly string[] keys = {"Health", "GunDamage", "Ammo", "RegenCap", "FriendlyFire", "Enemies", "Patrols", "Medicine", "AmmoPacks", "Tools", "Disinfection", "Consumables", "Doors", "Foam", "RegenRate", "FallDamage", "WalkSpeed", "RunSpeed", "CrouchSpeed", "LadderSpeed", "JumpSpeed", "AirTime", "AirDamage", "JumpCount", "JumpStrength", "MedUse", "AmmoUse", "ToolUse", "DisinfectUse", "Magazine", "Gravity", "Vampirism", "Rocket", "Ice"};
    static readonly int[][] presets = { new[]{100, 100, 100, 20, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 1, 100, 100, 100, 100, 100, 100, 100, 0, 0, 0}, new[]{125, 110, 120, 35, 75, 90, 80, 125, 125, 120, 125, 120, 130, 125, 125, 75, 100, 100, 105, 110, 100, 125, 75, 1, 100, 100, 100, 100, 100, 100, 100, 0, 0, 0}, new[]{150, 125, 150, 50, 50, 75, 60, 150, 150, 150, 150, 150, 175, 150, 150, 50, 105, 105, 115, 125, 100, 150, 50, 1, 100, 100, 100, 100, 100, 100, 100, 0, 0, 0} };
    internal static readonly int[] min = SliderInfo.min, max = SliderInfo.max;
    static readonly string[] languages = {"English", "Русский", "Deutsch", "Français", "Español"};
    static readonly string[] codes = { "en", "ru", "de", "fr", "es" };
    static ConfigEntry<string> language = null!;
    static int lang;
    static readonly Dictionary<string,string[]> translations = new()
    {
        ["JumpCount"] = new[] {"Multi-jump", "Мультипрыжок", "Mehrfachsprung", "Sauts multiples", "Salto múltiple"},
        ["JumpStrength"] = new[] {"Air jump power", "Сила в воздухе", "Luftsprungkraft", "Force en l’air", "Potencia en el aire"},
        ["Magazine"] = new[] {"Magazine size", "Размер магазина", "Magazingröße", "Taille du chargeur", "Capacidad del cargador"},
        ["Gravity"] = new[] {"Gravity", "Гравитация", "Schwerkraft", "Gravité", "Gravedad"},
        ["Vampirism"] = new[] {"Vampirism", "Вампиризм", "Vampirismus", "Vampirisme", "Vampirismo"},
        ["Rocket"] = new[] {"Rocket sprint", "Ракетный спринт", "Raketensprint", "Sprint fusée", "Esprint cohete"},
        ["Ice"] = new[] {"Icy floor", "Ледяной пол", "Eisboden", "Sol gelé", "Suelo helado"},
        ["MedUse"] = new[] {"Medipack healing", "Лечение аптечкой", "Heilung pro Medikit", "Soins par kit", "Cura por botiquín"},
        ["AmmoUse"] = new[] {"Ammo per use", "Патроны за раз", "Munition pro Einsatz", "Munitions par dose", "Munición por uso"},
        ["ToolUse"] = new[] {"Tool charge per use", "Заряд за раз", "Ladung pro Einsatz", "Charge par dose", "Carga por uso"},
        ["DisinfectUse"] = new[] {"Disinfection per use", "Дезинфекция за раз", "Desinfektion pro Dosis", "Désinfection par dose", "Desinfección por uso"},
        ["Range"] = new[] {"Range", "Диапазон", "Bereich", "Plage", "Rango"},
        ["Nav"] = new[] {
            "Arrows / D-pad: navigate and adjust     Tab / LB / RB: tabs     Enter / A: select",
            "Стрелки / крестовина: управление     Tab / LB / RB: вкладки     Enter / A: выбор",
            "Pfeile / Steuerkreuz: steuern     Tab / LB / RB: Tabs     Enter / A: Auswahl",
            "Flèches / croix : naviguer     Tab / LB / RB : onglets     Entrée / A : choisir",
            "Flechas / cruceta: navegar     Tab / LB / RB: pestañas     Enter / A: elegir"
        },
        ["Balance"] = new[] {"BALANCE", "БАЛАНС", "BALANCE", "ÉQUILIBRE", "EQUILIBRIO"},
        ["Player"] = new[] {"Player", "Игрок", "Spieler", "Joueur", "Jugador"},
        ["Expedition"] = new[] {"Expedition", "Экспедиция", "Expedition", "Expédition", "Expedición"},
        ["Settings"] = new[] {"Settings", "Настройки", "Einstellungen", "Paramètres", "Ajustes"},
        ["Host"] = new[] {"Host", "Хост", "Host", "Hôte", "Anfitrión"},
        ["All"] = new[] {"All", "Все", "Alle", "Tous", "Todos"},
        ["Edit"] = new[] {"Editing:", "Правки:", "Bearbeitung:", "Édition :", "Edición:"},
        ["Wait"] = new[] {"Waiting", "Ожидание", "Warten", "Attente", "Espera"},
        ["Original"] = new[] {"Original", "Оригинал", "Original", "Original", "Original"},
        ["Medium"] = new[] {"Medium", "Средний", "Mittel", "Moyen", "Medio"},
        ["Easy"] = new[] {"Easy", "Лёгкий", "Leicht", "Facile", "Fácil"},
        ["Custom"] = new[] {"Custom", "Пользовательский", "Individuell", "Personnalisé", "Personalizado"},
        ["Language"] = new[] {"Language", "Язык", "Sprache", "Langue", "Idioma"},
        ["Local"] = new[] {"Only you see this change. Your language is saved on this device.", "Язык меняется только у вас и сохраняется на этом устройстве.", "Die Sprache wird nur auf diesem Gerät geändert und gespeichert.", "La langue est enregistrée sur cet appareil et ne change que pour vous.", "El idioma se guarda en este dispositivo y solo cambia para ti."},
        ["Join"] = new[] {"Join or create a lobby", "Создайте лобби или войдите в него", "Lobby erstellen oder beitreten", "Créez ou rejoignez un salon", "Crea una sala o únete a una"},
        ["Hint"] = new[] {"You can adjust the balance in the lobby before the drop.", "Настроить баланс можно в лобби до начала спуска.", "Die Balance lässt sich vor dem Abstieg in der Lobby ändern.", "Vous pouvez régler l’équilibre dans le salon avant la descente.", "Puedes ajustar el equilibrio en la sala antes del descenso."},
        ["Locked"] = new[] {"Balance settings are locked", "Настройки баланса заблокированы", "Balance gesperrt", "Réglages verrouillés", "Ajustes bloqueados"},
        ["Conflict"] = new[] {"Earlier change applied", "Принято более раннее изменение", "Frühere Änderung übernommen", "Modification précédente appliquée", "Se aplicó el cambio anterior"},
        ["Timeout"] = new[] {"No response from host. Check the settings code.", "Нет ответа хоста. Проверьте код настроек.", "Keine Antwort vom Host. Einstellungscode prüfen.", "L’hôte ne répond pas. Vérifiez le code des réglages.", "El anfitrión no responde. Comprueba el código de ajustes."},
        ["Error"] = new[] {"Could not apply settings. Check LogOutput.log.", "Ошибка применения. Проверьте LogOutput.log.", "Fehler beim Anwenden. Siehe LogOutput.log.", "Échec de l’application. Consultez LogOutput.log.", "No se pudieron aplicar los ajustes. Consulta LogOutput.log."},
        ["AmmoNote"] = new[] {"Ammo affects starting supplies and capacity for both weapons.", "Боезапас включает стартовый запас и лимит обоих видов оружия.", "Munition ändert Startvorrat und Kapazität beider Waffen.", "Les munitions incluent le stock initial et la capacité des deux armes.", "La munición incluye la reserva inicial y la capacidad de ambas armas."},
        ["FireNote"] = new[] {"Friendly fire is a percentage of normal damage to teammates.", "Огонь по своим указан относительно базового урона союзникам.", "Eigenbeschuss bezieht sich auf den normalen Schaden an Verbündeten.", "Le tir allié est un pourcentage des dégâts habituels infligés aux alliés.", "El fuego amigo se expresa como porcentaje del daño normal a aliados."},
        ["EnemyNote"] = new[] {"Enemy and supply counts vary by zone. Alarm waves are unchanged.", "Число врагов и наборов зависит от зоны. Волны тревог не меняются.", "Gegner und Vorräte variieren je nach Zone. Alarmwellen bleiben gleich.", "Ennemis et ressources varient par zone. Les vagues d’alarme restent identiques.", "Los enemigos y recursos varían por zona. Las oleadas de alarma no cambian."},
        ["FoamNote"] = new[] {"Foam strengthens doors. The amount needed to seal a door stays the same.", "Пена укрепляет дверь. Расход на полную герметизацию остаётся прежним.", "Schaum verstärkt Türen. Die zum Versiegeln benötigte Menge bleibt gleich.", "La mousse renforce les portes. La quantité requise pour les sceller reste la même.", "La espuma refuerza las puertas. La cantidad necesaria para sellarlas no cambia."},
        ["Health"] = new[] {"Health", "Здоровье", "Gesundheit", "Santé", "Salud"},
        ["GunDamage"] = new[] {"Weapon damage", "Урон оружия", "Waffenschaden", "Dégâts des armes", "Daño de armas"},
        ["Ammo"] = new[] {"Ammo and capacity", "Боезапас и лимит", "Munition und Kapazität", "Munitions et capacité", "Munición y capacidad"},
        ["RegenCap"] = new[] {"Regen limit", "Предел регенерации", "Regenerationslimit", "Limite de régénération", "Límite de regeneración"},
        ["FriendlyFire"] = new[] {"Friendly fire", "Огонь по своим", "Eigenbeschuss", "Tir allié", "Fuego amigo"},
        ["Enemies"] = new[] {"Enemy budget", "Бюджет противников", "Gegnerbudget", "Budget des ennemis", "Presupuesto enemigo"},
        ["Patrols"] = new[] {"Patrol groups", "Группы патрулей", "Patrouillen", "Groupes de patrouille", "Grupos de patrulla"},
        ["Medicine"] = new[] {"Medipacks", "Аптечки", "Medipacks", "Trousses de soins", "Botiquines"},
        ["AmmoPacks"] = new[] {"Ammo per zone", "Патроны в зоне", "Munition pro Zone", "Munitions par zone", "Munición por zona"},
        ["Tools"] = new[] {"Tool refills", "Заряды инструментов", "Werkzeugladungen", "Recharges d’outils", "Recargas de equipo"},
        ["Disinfection"] = new[] {"Disinfection", "Дезинфекция", "Desinfektion", "Désinfection", "Desinfección"},
        ["Consumables"] = new[] {"Consumables", "Расходники", "Verbrauchsgüter", "Consommables", "Consumibles"},
        ["Doors"] = new[] {"Door strength", "Прочность дверей", "Türstärke", "Solidité des portes", "Resistencia de puertas"},
        ["Foam"] = new[] {"Foam effectiveness", "Эффективность пены", "Schaumwirkung", "Efficacité de la mousse", "Eficacia de la espuma"},
        ["Advanced"] = new[] {"Advanced", "Расширенные", "Erweitert", "Avancé", "Avanzado"},
        ["RegenRate"] = new[] {"Health regen rate", "Скорость регенерации", "Heilungsrate", "Régénération par sec.", "Regeneración por seg."},
        ["FallDamage"] = new[] {"Fall damage", "Урон от падения", "Fallschaden", "Dégâts de chute", "Daño por caída"},
        ["WalkSpeed"] = new[] {"Walk speed", "Скорость ходьбы", "Gehtempo", "Vitesse de marche", "Velocidad al caminar"},
        ["RunSpeed"] = new[] {"Super speed", "Суперскорость", "Supertempo", "Super vitesse", "Supervelocidad"},
        ["CrouchSpeed"] = new[] {"Crouch speed", "Скорость в приседе", "Schleichtempo", "Vitesse accroupie", "Velocidad en cuclillas"},
        ["LadderSpeed"] = new[] {"Ladder speed", "Скорость на лестнице", "Klettertempo", "Vitesse sur échelle", "Velocidad en escalera"},
        ["JumpSpeed"] = new[] {"Super jump", "Суперпрыжок", "Supersprung", "Super saut", "Supersalto"},
        ["AirTime"] = new[] {"Air supply duration", "Запас воздуха", "Luftvorrat", "Durée de la réserve d’air", "Duración del aire"},
        ["AirDamage"] = new[] {"Suffocation damage", "Урон от удушья", "Erstickungsschaden", "Dégâts d’asphyxie", "Daño por asfixia"},
        ["AdvancedNote"] = new[] {"100% is the base value. Regen rate does not change the health cap.", "100 % — базовое значение. Скорость регенерации не меняет её предел.", "100 % ist der Basiswert. Die Heilungsrate ändert das Limit nicht.", "100 % est la valeur de base. La vitesse de soin ne change pas le plafond.", "100 % es el valor base. La regeneración no cambia el límite de salud."},
        ["JumpNote"] = new[] {"Jump velocity affects height. Higher jumps can increase fall damage.", "Скорость отрыва влияет на высоту прыжка и риск урона при падении.", "Höhere Sprünge können den Fallschaden erhöhen.", "Un saut plus haut peut augmenter les dégâts de chute.", "Los saltos más altos pueden aumentar el daño por caída."},
    };
    static string T(string key) => translations[key][lang];
    static void SetLanguage(int index)
    {
        lang = index;
        language.Value = codes[index];
        if (!cfg.SaveOnConfigSet) cfg.Save();
    }
    static readonly ConfigEntry<float>[] fields = new ConfigEntry<float>[SharedLobby.N];
    static ConfigFile cfg = null!;
    internal static bool Failure;
    internal static void Bind(ConfigFile config)
    {
        cfg = config;
        language = cfg.Bind("Local", "Language", "en", "Menu language (en, ru, de, fr, es). Local only.");
        lang = Math.Max(0, Array.IndexOf(codes, language.Value));
        float legacy = cfg.Bind("Balance", "DoubleJump", 0f, "Legacy jump setting").Value;
        cfg.Remove(new ConfigDefinition("Balance", "DoubleJump"));
        for (int i = 0; i < keys.Length; i++)
        {
            var limits = new AcceptableValueRange<float>(min[i], max[i]);
            string unit = i == SliderInfo.JumpCount ? "" : " (%)";
            float initial = i == SliderInfo.JumpCount && legacy >= 50 ? 2 : presets[0][i];
            fields[i] = cfg.Bind("Balance", keys[i], initial,
                new ConfigDescription(translations[keys[i]][0] + unit + " — " + SliderInfo.Help[keys[i]][0], limits));
        }
    }
    internal static int[]? Session;
    internal static int[] Local() => fields.Select((f,i) => float.IsFinite(f.Value)
        ? Math.Clamp((int)Math.Round(f.Value / SliderInfo.Step(i)) * SliderInfo.Step(i), min[i], max[i]) : presets[0][i]).ToArray();
    internal static int[] Effective => Session ?? local;
    private static int[] local = Array.Empty<int>();
    internal static void Reload() { Session = null; local = Local(); }
    static int V(int i) => Effective[i];
    static bool open, client, failedUI;
    static int tab;
    static int[] draft = new int[SharedLobby.N];
    static string message = "";
    static int guard = -1;
    internal static bool Block => open || (guard >= 0 && Time.frameCount <= guard);
    static bool Allowed => !Lobby.Locked && GameStateManager.CurrentStateName == eGameStateName.Lobby;
    static SharedLobby Room => Lobby.Room;
    static readonly bool[] dirty = new bool[SharedLobby.N];
    static readonly long[] basis = new long[SharedLobby.N];
    static readonly float[] waitUntil = new float[SharedLobby.N];
    static float notice;
    static int start => tab == 0 ? 0 : tab == 1 ? 5 : 14;
    static int end => tab == 0 ? 5 : tab == 1 ? 14 : SharedLobby.N;
    const int Permissions = -3, Tabs = -2, Profiles = -1;
    static int selected, choice;
    static float s, x, y;
    static bool edit => Lobby.Active && (SNet.IsMaster || (client && Lobby.Received && Room.Shared))
        && !Failure && BalanceData.Ready;
    static int[] Current() => (int[])Effective.Clone();
    static void CopyValues()
    {
        draft = Current();
        Room.Stamps.CopyTo(basis, 0);
        Array.Clear(dirty); Array.Clear(waitUntil); notice = 0;
    }
    static void Refresh()
    {
        for (int i = 0; i < SharedLobby.N; i++)
        {
            int n = V(i);
            if (basis[i] != Room.Stamps[i] || !edit)
            {
                if ((dirty[i] || waitUntil[i] > 0) && draft[i] != n)
                {
                    notice = Time.unscaledTime + 3;
                    message = T(keys[i]) + " · " + T("Conflict");
                }
                basis[i] = Room.Stamps[i]; dirty[i] = false; waitUntil[i] = 0;
            }
            if (waitUntil[i] > 0 && Time.unscaledTime >= waitUntil[i])
            {
                waitUntil[i] = 0; message = T("Timeout"); notice = Time.unscaledTime + 3;
            }
            if (!dirty[i] && waitUntil[i] == 0) draft[i] = n;
        }
        if (!dirty.Any(v => v)) autosave.Cancel();
    }
    static readonly LobbyDebounce autosave = new();
    static void Finish() { if (lobby) Commit(true); Close(); }
    static void Close()
    {
        autosave.Cancel();
        if (!open) return;
        open = false;
        guard = Time.frameCount + 2;
    }
    internal static void Leave() { if (open) Close(); }
    internal static void CloseError(Exception e)
    {
        if (!failedUI) Plugin.Logger.LogError("F6 menu: " + e);
        failedUI = true; Close();
    }
    internal static void Accept(byte[] patch, bool remote)
    {
        var current = Current();
        if (!Room.Merge(patch, current, min, max, remote)) return;

        // Only the host accepts patches. Clients receive snapshots in Lobby.OnSnapshot.
        var old = cfg.SaveOnConfigSet;
        cfg.SaveOnConfigSet = false;
        try
        {
            for (int i = 0; i < SharedLobby.N; i++)
            {
                if (fields[i].Value != current[i]) fields[i].Value = current[i];
            }
            cfg.Save();
        }
        catch (IOException ex) { Plugin.Logger.LogError("Could not save lobby settings: " + ex.Message); }
        catch (UnauthorizedAccessException ex) { Plugin.Logger.LogError("Could not save lobby settings: " + ex.Message); }
        finally { cfg.SaveOnConfigSet = old; }

        local = current;
        Session = current;
        Lobby.Commit();
        Plugin.Logger.LogInfo("F6 lobby " + Room.Revision + " " + string.Join(",", current));
    }
    static void Commit(bool immediate)
    {
        if (!Allowed || !edit) return;
        Refresh();
        if (!autosave.Take(Time.unscaledTime, false, immediate)) return;
        var patch = Room.Edit(draft, dirty);
        if (client)
        {
            Lobby.SendEdit(patch);
            for (int i = 0; i < SharedLobby.N; i++) if (dirty[i]) waitUntil[i] = Time.unscaledTime + 3;
        }
        else Accept(patch, false);
        Array.Clear(dirty);
        Refresh();
    }
    static int RowStep => tab == 3 ? 27 : 30;
    const int RowTop = 123;
    static bool lobby;
    static bool viewing => openedAt == eGameStateName.InLevel;
    static float toastUntil;
    static eGameStateName openedAt;
    static readonly string[] tabs = { "Player", "Expedition", "Settings", "Advanced" };
    static readonly int[] edges = {21, 100, 222, 337, 469};
    static int LangX(int i) => 21 + i * 586 / 5;
    static int Footer => viewing ? 83 : 31;
    static float Height => !open ? 96 : Footer + (tab == 2 ? 211 : !lobby && !viewing ? 188 : RowTop + (end - start) * RowStep + 70);
    static int AccessX(int mode) => 333 + mode * 76;
    static readonly string[] profileNames = { "Original", "Medium", "Easy", "Custom" };
    static readonly int[] custom = new int[SharedLobby.N];
    static readonly bool[] remembered = new bool[4];
    static int ActiveProfile()
    {
        for (int j = 0; j < presets.Length; j++)
        {
            int i = start;
            while (i < end && draft[i] == presets[j][i]) i++;
            if (i == end) return j;
        }
        return presets.Length;
    }
    static void ChooseProfile(int j)
    {
        if (j == presets.Length && !remembered[tab]) return;
        if (ActiveProfile() == presets.Length)
        {
            Array.Copy(draft, start, custom, start, end - start);
            remembered[tab] = true;
        }
        var target = j == presets.Length ? custom : presets[j];
        for (int i = start; i < end; i++) Set(i, target[i]);
    }
    static int PresetX(int mode) => 21 + mode * 586 / 4;
    static int PresetWidth(int mode) => PresetX(mode + 1) - PresetX(mode);
    static void ChooseAccess(int mode)
    {
        if (client || !edit || Room.Shared == (mode == 1)) return;
        Commit(true);
        Room.Switch();
        Lobby.Commit();
        CopyValues();
    }
    static void Layout()
    {
        s = Math.Min(1.25f, Math.Min(Screen.width / 680f, Screen.height / Math.Max(576f, Height + 22f)));
        x = (Screen.width - 628 * s) / 2; y = (Screen.height - Height * s) / 2;
    }
    static int Row(int i) => RowTop + (i - start) * RowStep;
    static void Page(int i) { tab = i; selected = Tabs; }
    static void Set(int i, int n)
    {
        int value = Math.Clamp(n, min[i], max[i]);
        if (draft[i] == value || waitUntil[i] > 0) return;
        draft[i] = value; dirty[i] = value != V(i);
        autosave.Changed(Time.unscaledTime, dirty.Any(v => v));
    }
    static void Navigate(int dx, int dy, bool apply)
    {
        bool canEdit = lobby && edit && (!client || Lobby.Received);
        bool inspect = viewing || lobby && (!client || Lobby.Received);
        if (!canEdit && selected is Profiles or Permissions) selected = Tabs;
        if (selected == Tabs)
        {
            if (dx != 0) { Page(MenuNavigation.Step(tab, dx, 0, tabs.Length)); return; }
            if (apply) dy = 1;
            if (dy == 0 || (tab != 2 && !inspect)) return;
        }
        if (tab == 2)
        {
            if (viewing) return;
            if (dy != 0) selected = selected == Tabs ? 0 : Tabs;
            else if (dx != 0) SetLanguage(MenuNavigation.Step(lang, dx, 0, languages.Length));
            return;
        }
        if (dy != 0)
        {
            selected = MenuNavigation.Row(selected, dy, start, end, !client, canEdit);
            if (selected == Profiles) choice = ActiveProfile();
            if (selected == Permissions) choice = Room.Shared ? 1 : 0;
            return;
        }
        if (!canEdit) return;
        if (selected >= 0)
        {
            if (dx != 0) Set(selected, draft[selected] + dx * SliderInfo.Step(selected));
            if (apply) Commit(true);
            return;
        }
        bool customAvailable = remembered[tab] || ActiveProfile() == presets.Length;
        int count = selected == Permissions ? 2 : (customAvailable ? profileNames.Length : presets.Length);
        choice = MenuNavigation.Step(choice, dx, 0, count);
        if (!apply) return;
        if (selected == Permissions) ChooseAccess(choice);
        else ChooseProfile(choice);
    }
    static void Toggle()
    {
        if (open) { Finish(); return; }
        openedAt = GameStateManager.CurrentStateName;
        lobby = Allowed;
        if (!lobby && !viewing && openedAt is not (eGameStateName.NoLobby or eGameStateName.Offline or eGameStateName.FakeLobby))
        {
            toastUntil = Time.unscaledTime + 2.5f;
            return;
        }
        toastUntil = 0;
        Plugin.Logger.LogInfo($"F6 opened in {openedAt}");
        if (lobby || viewing) { client = Lobby.Client; CopyValues(); }
        Page(0); message = ""; open = true;
    }
    internal static void Update()
    {
        if (failedUI) return;
        if (open && (GameStateManager.CurrentStateName != openedAt || lobby != Allowed || (lobby && client != Lobby.Client)))
        { Close(); return; }
        int pad = Gamepad.Poll(Time.unscaledTime, Application.isFocused);
        bool Press(int mask) => (pad & mask) != 0;
        if (Input.GetKeyDown(KeyCode.F6) || Press(Gamepad.Toggle)) { Toggle(); return; }
        if (!open) return;
        if (Input.GetKeyDown(KeyCode.Escape) || Press(Gamepad.Back)) { Finish(); return; }
        if (lobby) Refresh();
        if (Input.GetKeyDown(KeyCode.Tab) || Press(Gamepad.Previous | Gamepad.Next))
        {
            bool back = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || Press(Gamepad.Previous);
            Page(MenuNavigation.Step(tab, back ? -1 : 1, 0, tabs.Length));
        }
        else
        {
            int dx = Input.GetKeyDown(KeyCode.LeftArrow) || Press(Gamepad.Left) ? -1 :
                Input.GetKeyDown(KeyCode.RightArrow) || Press(Gamepad.Right) ? 1 : 0;
            int dy = Input.GetKeyDown(KeyCode.UpArrow) || Press(Gamepad.Up) ? -1 :
                Input.GetKeyDown(KeyCode.DownArrow) || Press(Gamepad.Down) ? 1 : 0;
            bool apply = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
                || Input.GetKeyDown(KeyCode.Space) || Press(Gamepad.Accept);
            Navigate(dx, dy, apply);
        }
        if (lobby && autosave.Pending) Commit(false);
    }
    static readonly Color bg = new(.062f, .092f, .115f, 1f), mint = new(.41f, .91f, .76f, 1f), white = new(.95f, .97f, .99f, 1f), soft = new(.66f, .74f, .79f, 1f), dark = new(.14f, .19f, .22f, 1f), hover = new(.21f, .31f, .34f, 1f);
    static readonly Color lockedTrack = new(.25f, .27f, .29f, 1f);
    static readonly Color lockedFill = new(.53f, .55f, .57f, 1f);
    static readonly Color lockedThumb = new(.68f, .70f, .72f, 1f);
    static GUIStyle? style;
    static Rect R(float a, float b, float w, float h) => new(x + s * a, y + s * b, s * w, s * h);
    static void Box(float a, float b, float w, float h, Color c) { GUI.color = c; GUI.DrawTexture(R(a, b, w, h), Texture2D.whiteTexture); }
    static void Text(string t, float a, float b, float w, float h, int size, Color c, TextAnchor anchor = TextAnchor.MiddleLeft)
    {
        GUI.color = Color.white;
        style ??= new GUIStyle(GUI.skin.label);
        style.fontSize = Math.Max(10, (int)Math.Round(size * s)); style.alignment = anchor; style.normal.textColor = c;
        GUI.Label(R(a, b, w, h), t, style);
    }
    internal static void Draw()
    {
        if (failedUI || (!open && Time.unscaledTime >= toastUntil) || Event.current.type != EventType.Repaint) return;
        Layout();
        var color = GUI.color;
        int depth = GUI.depth;
        try
        {
            GUI.depth = -10000;
            if (!open)
            {
                Box(0, 0, 628, Height, bg);
                Text(T("Locked"), 15, 13, 598, 32, 18, mint, TextAnchor.MiddleCenter);
                Text(T("Hint"), 15, 48, 598, 30, 15, soft, TextAnchor.MiddleCenter);
                return;
            }
            GUI.color = new Color(0, 0, 0, .46f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            Box(0, 0, 628, Height, bg);
            Box(21, Height - Footer, 586, 1, hover);
            if (viewing)
            {
                Text(T("Locked"), 21, Height - 82, 586, 26, 15, mint, TextAnchor.MiddleCenter);
                Text(T("Hint"), 21, Height - 57, 586, 24, 14, soft, TextAnchor.MiddleCenter);
                Box(21, Height - 31, 586, 1, hover);
            }
            Text(T("Nav"), 18, Height - 30, 592, 29, 13, soft, TextAnchor.MiddleCenter);
            Text("GTFO   /   " + T("Balance"), 21, 8, 201, 34, 18, white);
            Text("F6  /  ESC  /  B", 488, 9, 119, 32, 14, soft, TextAnchor.MiddleRight);
            Box(21, 77, 586, 1, hover);
            for (int j = 0; j < tabs.Length; j++)
            {
                int a = edges[j], w = edges[j+1]-a;
                if (selected == Tabs && tab == j) Box(a, 43, w, 33, dark);
                Text(T(tabs[j]), a, 43, w, 33, 16, tab == j ? mint : soft, TextAnchor.MiddleCenter);
                if (tab == j) Box(a, 76, w, 2, mint);
            }

            if (tab == 2)
            {
                Text(T("Language"), 21, 86, 586, 30, 16, white);
                for (int j = 0; j < languages.Length; j++)
                {
                    int a = LangX(j), w = LangX(j+1)-a;
                    Box(a, 123, w, 30, j == lang ? mint : dark);
                    if (selected != Tabs && j == lang) Box(a, 155, w, 2, white);
                    Text(languages[j], a, 123, w, 30, 15, j == lang ? bg : white, TextAnchor.MiddleCenter);
                }
                Text(T("Local"), 21, 163, 586, 32, 14, soft);
                return;
            }
            if (!lobby && !viewing)
            {
                Text(T("Join"), 21, 97, 586, 32, 18, mint, TextAnchor.MiddleCenter);
                Text(T("Hint"), 21, 132, 586, 30, 15, soft, TextAnchor.MiddleCenter);
                return;
            }
            if (client && !Lobby.Received)
            {
                Text(T("Wait"), 21, 100, 586, 40, 18, soft, TextAnchor.MiddleCenter);
                return;
            }
            string code = BalanceData.Code;
            string role = client ? (Lobby.Received ? T("Player") : T("Wait")) : T("Host");
            Text(role + " · " + (client && !Lobby.Received ? "—" : code), 469, 48, 138, 28, 13, soft, TextAnchor.MiddleRight);
            Text(T("Edit"), 222, 8, 102, 34, 15, soft, TextAnchor.MiddleRight);
            for (int j = 0; j < 2; j++)
            {
                bool active = Room.Shared == (j == 1);
                int a = AccessX(j);
                Box(a, 13, 76, 24, active ? mint : selected == Permissions && choice == j ? hover : dark);
                if (edit && selected == Permissions && choice == j) Box(a, 38, 76, 2, white);
                Text(T(j == 0 ? "Host" : "All"), a, 11, 76, 28, 14, active ? bg : white, TextAnchor.MiddleCenter);
            }
            int activeProfile = ActiveProfile();
            for (int j = 0; j < profileNames.Length; j++)
            {
                bool same = j == activeProfile;
                bool available = j < presets.Length || remembered[tab];
                int a = PresetX(j);
                Box(a, 86, PresetWidth(j), 28, same ? mint : selected == Profiles && choice == j ? hover : dark);
                if (edit && selected == Profiles && choice == j) Box(a, 115, PresetWidth(j), 2, white);
                Text(T(profileNames[j]), a, 86, PresetWidth(j), 28, 15, same ? bg : available ? white : soft, TextAnchor.MiddleCenter);
            }
            for (int i = start; i < end; i++)
            {
                int r = Row(i), mid = r + RowStep / 2;
                bool focus = selected == i;
                if (focus) Box(14, r, 600, RowStep, dark);
                Text(T(keys[i]), 21, mid - 14, 202, 28, 16, focus && edit ? mint : white);
                if (focus && edit)
                {
                    Text("<", 223, mid - 14, 30, 28, 16, mint, TextAnchor.MiddleCenter);
                    Text(">", 499, mid - 14, 30, 28, 16, mint, TextAnchor.MiddleCenter);
                }
                float fill = 222f * (draft[i] - min[i]) / (max[i] - min[i]);
                Box(265, mid - 1, 222, 2, edit ? hover : lockedTrack);
                if (fill > 0) Box(265, mid - 1, fill, 2, edit ? mint : lockedFill);
                Box(261 + fill, mid - 7, 8, 14, edit ? mint : lockedThumb);
                Text(draft[i] + (i == SliderInfo.JumpCount ? "" : " %"), 530, mid - 14, 77, 28, 16, !edit ? lockedThumb : waitUntil[i] > 0 ? soft : mint, TextAnchor.MiddleRight);
            }
            float bottom = Height - Footer - 65;
            Box(21, bottom, 586, 1, hover);
            string description = selected >= 0 ? SliderInfo.Help[keys[selected]][lang]
                : T(tab == 0 ? "AmmoNote" : tab == 1 ? "EnemyNote" : "AdvancedNote");
            Text(description, 21, bottom + 7, 588, 24, 14, soft);
            string unit = selected == SliderInfo.JumpCount ? "" : " %";
            string note = selected >= 0
                ? $"{T("Range")}  {min[selected]}–{max[selected]}{unit}     ·     {T("Original")}  {presets[0][selected]}{unit}"
                : T(tab == 0 ? "FireNote" : tab == 1 ? "FoamNote" : "JumpNote");
            Text(Failure ? T("Error") : Time.unscaledTime < notice ? message : note, 21, bottom + 30, 588, 24, 14, soft);
        }
        finally { GUI.color = color; GUI.depth = depth; }
    }
}
