using System;
using System.Collections.Immutable;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.Text;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using Dalamud.Utility;

namespace DeathRecap.UI;

public class ConfigWindow : Window {
    private readonly DeathRecapPlugin plugin;

    public ConfigWindow(DeathRecapPlugin plugin) : base(Loc.T("Death Recap Config"), ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoResize) {
        this.plugin = plugin;

        Size = new Vector2(580, 340);
    }

    public override void Draw() {
        var conf = plugin.Configuration;

        ImGui.TextUnformatted(Loc.T("Capture Settings"));
        ImGui.Separator();
        ImGui.Columns(3);
        foreach (var (k, v) in conf.EnumCaptureConfigs()) {
            ImGui.PushID(k);
            var bCapture = v.Capture;
            if (ImGui.Checkbox(Loc.F("Capture {0}", Loc.T(k)), ref bCapture)) {
                v.Capture = bCapture;
                conf.Save();
            }

            var notificationStyle = (int)v.NotificationStyle;
            ImGui.TextUnformatted(Loc.T("On Death"));
            if (ImGui.Combo("##2", ref notificationStyle, [Loc.T("Do Nothing"), Loc.T("Chat Message"), Loc.T("Show Popup"), Loc.T("Open Recap")])) {
                v.NotificationStyle = (NotificationStyle)notificationStyle;
                conf.Save();
            }

            var bOnlyInstances = v.OnlyInstances;
            if (ImGui.Checkbox(Loc.T("Only in instances"), ref bOnlyInstances)) {
                v.OnlyInstances = bOnlyInstances;
                conf.Save();
            }

            OnlyInInstancesTooltip();

            var bDisableInPvp = v.DisableInPvp;
            if (ImGui.Checkbox(Loc.T("Disable in PvP"), ref bDisableInPvp)) {
                v.DisableInPvp = bDisableInPvp;
                conf.Save();
            }

            ImGui.PopID();
            ImGui.NextColumn();
        }

        ImGui.Columns();
        ImGui.Separator();
        ImGui.Spacing();
        ImGui.TextUnformatted(Loc.T("General Settings"));
        ImGui.Spacing();
        var chatTypes = Enum.GetValues<XivChatType>();
        var chatType = Array.IndexOf(chatTypes, conf.ChatType);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(Loc.T("Chat Message Type"));
        ImGui.SameLine();
        ImGui.SetNextItemWidth(150 * ImGuiHelpers.GlobalScale);
        if (ImGui.Combo("##3", ref chatType, chatTypes.Select(ChatTypeName).ToImmutableList(),
                10)) {
            conf.ChatType = chatTypes[chatType];
            conf.Save();
        }

        ChatMessageTypeTooltip();

        var bShowTip = conf.ShowTip;
        if (ImGui.Checkbox(Loc.T("Show chat tip"), ref bShowTip)) {
            conf.ShowTip = bShowTip;
            conf.Save();
        }

        ChatTipTooltip();
        var keepEventsFor = conf.KeepCombatEventsForSeconds;
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(Loc.T("Keep Events for (sec)"));
        ImGui.SameLine(ImGuiHelpers.GlobalScale * 140);
        ImGui.SetNextItemWidth(ImGuiHelpers.GlobalScale * 150);
        if (ImGui.InputInt("##4", ref keepEventsFor, 10)) {
            conf.KeepCombatEventsForSeconds = keepEventsFor;
            conf.Save();
        }

        var keepDeathsFor = conf.KeepDeathsForMinutes;
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(Loc.T("Keep Deaths for (min)"));
        ImGui.SameLine(ImGuiHelpers.GlobalScale * 140);
        ImGui.SetNextItemWidth(ImGuiHelpers.GlobalScale * 150);
        if (ImGui.InputInt("##5", ref keepDeathsFor, 10)) {
            conf.KeepDeathsForMinutes = keepDeathsFor;
            conf.Save();
        }
    }

    private static void ChatMessageTypeTooltip() {
        if (ImGui.IsItemHovered()) {
            ImGui.SetTooltip(Loc.T("Filter category of the \"Chat Message\" death notification.\n") +
                             Loc.T("\"Debug\" will show up in all chat tabs regardless of configuration.\n") +
                             Loc.T("Note that this will only affect the way the notification is displayed to you. They will never be visible to others."));
        }
    }

    private static void ChatTipTooltip() {
        if (ImGui.IsItemHovered()) {
            ImGui.SetTooltip(Loc.T("Prints the command in the chat to reopen the window the first time you close the Death Recap."));
        }
    }

    private static void OnlyInInstancesTooltip() {
        if (ImGui.IsItemHovered()) {
            ImGui.SetTooltip(Loc.T("Will only show a death notification when in an instance (e.g. a Dungeon)"));
        }
    }
    // The chat type's name as Dalamud's XivChatTypeInfo gives it (the enum name where it has none), through the catalog.
    private static string ChatTypeName(XivChatType type) => type switch {
        XivChatType.None => Loc.T("None"),
        XivChatType.Debug => Loc.T("Debug"),
        XivChatType.Urgent => Loc.T("Urgent"),
        XivChatType.Notice => Loc.T("Notice"),
        XivChatType.Say => Loc.T("Say"),
        XivChatType.Shout => Loc.T("Shout"),
        XivChatType.TellOutgoing => Loc.T("TellOutgoing"),
        XivChatType.TellIncoming => Loc.T("Tell"),
        XivChatType.Party => Loc.T("Party"),
        XivChatType.Alliance => Loc.T("Alliance"),
        XivChatType.Ls1 => Loc.T("Linkshell 1"),
        XivChatType.Ls2 => Loc.T("Linkshell 2"),
        XivChatType.Ls3 => Loc.T("Linkshell 3"),
        XivChatType.Ls4 => Loc.T("Linkshell 4"),
        XivChatType.Ls5 => Loc.T("Linkshell 5"),
        XivChatType.Ls6 => Loc.T("Linkshell 6"),
        XivChatType.Ls7 => Loc.T("Linkshell 7"),
        XivChatType.Ls8 => Loc.T("Linkshell 8"),
        XivChatType.FreeCompany => Loc.T("Free Company"),
        XivChatType.NoviceNetwork => Loc.T("Novice Network"),
        XivChatType.CustomEmote => Loc.T("Custom Emotes"),
        XivChatType.StandardEmote => Loc.T("Standard Emotes"),
        XivChatType.Yell => Loc.T("Yell"),
        XivChatType.CrossParty => Loc.T("Party"),
        XivChatType.PvPTeam => Loc.T("PvP Team"),
        XivChatType.Echo => Loc.T("Echo"),
        XivChatType.SystemError => Loc.T("SystemError"),
        XivChatType.SystemMessage => Loc.T("SystemMessage"),
        XivChatType.GatheringSystemMessage => Loc.T("GatheringSystemMessage"),
        XivChatType.ErrorMessage => Loc.T("ErrorMessage"),
        XivChatType.NPCDialogue => Loc.T("NPCDialogue"),
        XivChatType.NPCDialogueAnnouncements => Loc.T("NPCDialogueAnnouncements"),
        XivChatType.RetainerSale => Loc.T("RetainerSale"),
        XivChatType.CrossLinkShell1 => Loc.T("Crossworld Linkshell 1"),
        XivChatType.CrossLinkShell2 => Loc.T("Crossworld Linkshell 2"),
        XivChatType.CrossLinkShell3 => Loc.T("Crossworld Linkshell 3"),
        XivChatType.CrossLinkShell4 => Loc.T("Crossworld Linkshell 4"),
        XivChatType.CrossLinkShell5 => Loc.T("Crossworld Linkshell 5"),
        XivChatType.CrossLinkShell6 => Loc.T("Crossworld Linkshell 6"),
        XivChatType.CrossLinkShell7 => Loc.T("Crossworld Linkshell 7"),
        XivChatType.CrossLinkShell8 => Loc.T("Crossworld Linkshell 8"),
        _ => type.ToString(),
    };
}
