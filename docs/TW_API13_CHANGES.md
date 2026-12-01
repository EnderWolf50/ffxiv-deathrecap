# DeathRecap Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Kouzukii/ffxiv-deathrecap>, remote `upstream`, branch `master`. The maintained fork is <https://github.com/EnderWolf50/ffxiv-deathrecap>, remote `origin`.
- Base: `fdc149f4aa013eb1def0747a2dc9d30f7f17f326` ("Bump Version", 2025-08-10), with no tag. `DeathRecap.csproj` declares `Dalamud.NET.Sdk/13.0.0` and version `1.13.2.1`; `packages.lock.json` pins DalamudPackager `13.0.0` for .NET 9.
- The next first-parent upstream revision is `d1960a973781b86a0bb4b31c80a9b42ee7f245e0` ("Update to Dalamud 14 and FFXIV 7.4", 2025-12-20). Its project diff moves SDK `13.0.0` to `14.0.1`. Its first parent is the base above, confirming the last upstream API 13 revision. No step back was needed.
- Reference: <https://github.com/cycleapple/ffxiv-deathrecap>, remote `reference`, branch `api13-tw`, tip `c95d352cbef8893c28f928c4bbab9cef6e973f5c`. Its merge base with upstream is exactly the selected base. It is a comparison source only.
- Submodules: none. No CI workflow, global.json, or additional build project exists at the base; `DeathRecap.sln` contains only `DeathRecap.csproj`.

## Changes

- `AGENTS.md`: points future branch work to this maintenance record.
- `docs/TW_API13_CHANGES.md`: records lineage, compatibility evidence, build results, and pending runtime checks.
- Traditional Chinese (Taiwan) interface localization: added `Loc.cs`, embedded `Localization/zh-TW.json` (72 catalog entries) in `DeathRecap.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped player-facing UI, tooltip, popup, command help, and chat strings in `DeathRecapPlugin.cs`, `Events/CombatEventCapture.cs`, `Events/Death.cs`, `UI/ConfigWindow.cs`, `UI/DeathRecapWindow.cs`, and `UI/NotificationHandler.cs` with `Loc.T`/`Loc.F` (active only when Dalamud's `UiLanguage == "tw"`, falling back to English otherwise). Hard-coded the manifest `punchline` and `description` in `DeathRecap.yaml`.

Reference changes reviewed and skipped (counts are per category, with paths grouped by purpose rather than changed lines):

- Interface translation/localization: 3 files (`DeathRecap.yaml`, `UI/ConfigWindow.cs`, `UI/DeathRecapWindow.cs`). Preserve the upstream English interface.
- Version/repository/packaging metadata: 2 files (`DeathRecap.csproj`, `DeathRecap.yaml`). The two reference commits raise the version to `1.13.2.2`, then `1.13.2.3`, add explicit assembly/file versions, and change the repository URL. None is required for this build. The reference tip ships assembly version `1.13.2.3`; this branch retains `1.13.2.1`.
- Required Taiwan runtime fixes: 0.
- Feature or behavior changes/upstream backports: 0.

The reference has 2 commits affecting 4 distinct files; `DeathRecap.yaml` participates in both localization and metadata categories. `Events/`, `Game/`, `Extensions.cs`, and `Service.cs` are unchanged between the base and reference.

All Action/Status lookups in `Events/CombatEventCapture.cs` and `UI/DeathRecapWindow.cs` omit an explicit language. The target installation's `IDataManager.GetExcelSheet` XML documentation says an omitted/null language uses the default language. There are no `ClientLanguage` switches, explicit English-sheet reads, or game-dialog/chat-text parsers in the source. The Taiwan text dump inspected during the audit contains Action and Status strings. No language adapter or translated text is required by the source audit.
- Traditional Chinese, gap round: the Chat Message Type combo in `UI/ConfigWindow.cs` drew Dalamud's `XivChatTypeInfo` names (or the enum name); `ChatTypeName` now maps each `XivChatType` to a `Loc.T` literal holding that same English text, with channel names from the Taiwan chat log filter rows, and the tooltip names the Debug type as 「除錯」 to match.
- Traditional Chinese, review fixes: the Chat Message Type combo in `UI/ConfigWindow.cs` uses `Loc.Label`, so each item keeps its English ID under `tw`. Dalamud names both `Party` and `CrossParty` "Party"; `CrossPartyName` keeps that English but renders `CrossParty` under its own key `Cross-world Party`, 「跨界組隊」 (Addon 10902), where it had shown 「小隊」 twice.
- Translation breakage fix: an auto-attack is stored in the combat event as upstream's English `Auto-attack` again (`Events/CombatEventCapture.cs`), so the JSON clipboard export carries English whatever the language was when it was captured; `DeathRecapWindow.ActionName` translates it where the recap table, chart and summary draw it.

## Build and package

Run from the repository root in PowerShell, using the machine-local `DALAMUD_HOME` for the Taiwan installation:

```powershell
dotnet restore DeathRecap.csproj --locked-mode "-p:DalamudLibPath=$env:DALAMUD_HOME/" --nologo
dotnet build DeathRecap.csproj -c Release --no-restore "-p:DalamudLibPath=$env:DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `fdc149f4aa013eb1def0747a2dc9d30f7f17f326`. Only documentation sits above that commit; the production source is identical to it.

- Evaluated `DalamudLibPath`: the directory selected by `DALAMUD_HOME`; evaluated target framework: `net9.0-windows`; lockfile restore enabled.
- Restore and Release build succeeded with 0 errors. Two existing CS0618 warnings concern `IPartyMember.ObjectId` in `ConditionEvaluator.cs` and `UI/DeathRecapWindow.cs`.
- Package: `bin/Release/DeathRecap/latest.zip`.
- Packaged manifest: `DeathRecap.json`, `InternalName` `DeathRecap`, `DalamudApiLevel` `13`, `AssemblyVersion` `1.13.2.1`.
- SHA-256: `5d3a9d68183c9021b44dcae6e215610c53daa0cdf337755ce6f6be3b1a6ddf38`.
- Registry fields for the coordinator: folder `ffxiv-deathrecap`, project `DeathRecap.csproj`, internalName/deployFolder `DeathRecap`, fork `EnderWolf50/ffxiv-deathrecap`, upstream `Kouzukii/ffxiv-deathrecap`. No additional build properties are required beyond the explicit machine-local `DalamudLibPath`.
- No deployment or release was performed.

## Runtime verification

Confirmed in game: none.

Mechanical signature checks against the installed Taiwan executable on 2026-11-27:

- The home repository's signature scanner found 2 source-declared patterns (2 distinct), 0 missing, 0 missing outside FFXIVClientStructs.
- `Events/CombatEventCapture.cs:32`: `E8 ?? ?? ?? ?? 0F B7 0B 83 E9 64`, ActorControl hook, 1 match.
- `Events/CombatEventCapture.cs:35`: `48 8B C4 44 88 40 18 89 48 08`, EffectResult hook, 1 match.
- The scanner does not extract the non-literal signature used at `Events/CombatEventCapture.cs:44`. A separate reflection probe loaded the target installation's `FFXIVClientStructs.dll` and read `ActionEffectHandler.Addresses.Receive.String`: `E8 ?? ?? ?? ?? 48 8B 8D ?? ?? ?? ?? 48 33 CC E8 ?? ?? ?? ?? 48 81 C4 00 05 00 00 ?? ?? ?? ?? ??`. Scanning that string against the same executable gave 1 match.
- All three hooks are mandatory: `DeathRecapPlugin` constructs `CombatEventCapture`, which initializes attributes, creates the ActionEffect hook, and enables all three hooks unconditionally. No missing patterns require triage.

Pending in the Taiwan client:

- Load/reload the plugin and open `/dr`, `/deathrecap`, and configuration.
- Capture self and party deaths, damage, direct healing, DoT/HoT, status changes, and source mitigation; confirm action/status names and icons from the client sheets.
- Check the unchanged packed layouts `AddStatusEffect` in `Game/EffectResult.cs` and `StatusEffectAddEntry` in `Game/EffectResultEntry.cs`, including effect count, status ID, stack count, duration, and source actor. The reference changes no offsets or layouts. Signature matches do not validate packet layout or detour ABI.
- Confirm HP/barrier snapshots (`Extensions.cs`), filters, notification modes, retention, detailed view, and the existing experimental histogram against live combat events.
- With Dalamud language set to `tw`, the configuration's Chat Message Type combo lists 說話, 小隊, 通訊貝1 and the rest, and a chat death notification goes to the chosen channel; in English it lists Say, Party, Linkshell 1 as before.
- With Dalamud language set to `tw`, open `/dr` and configuration, trigger a death notification (popup and chat link), and verify all labels, tooltips, relative timestamps, and chat messages display in Traditional Chinese; then switch Dalamud to English and verify the windows and notifications revert to English.
- Chat Message Type combo after the review fixes: in English it lists the same names as upstream (`Party` twice); under `tw` Party reads 「小隊」 and CrossParty 「跨界組隊」, and picking either still saves that type.
- Auto-attack after the breakage fix: die to auto-attacks with Dalamud language `tw`: the recap table, chart labels and summary read 自動攻擊; switch to English without a new death: the same recap reads `Auto-attack`; a Debug build's Copy combat events as JSON holds `Auto-attack`.

No user decision blocks branch publication. Runtime confirmation remains a separate acceptance step.

## Rebase policy

Keep the branch based on the upstream SHA above; never substitute the reference fork as its base. The next upstream revision crosses to API 14. Review later fixes individually against the Taiwan API 13 assemblies and executable, retain upstream interface/version behavior, and repeat build, package, signature, and runtime checks. Add regional changes only when target-client evidence demonstrates an existing feature fails without them.
