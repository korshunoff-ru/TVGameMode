# Edge case audit (spec §6)

Statuses: **verified** (there is an automated test or a manual run), **verified on fakes** (behaviour confirmed by tests with port fakes, the adapter was not checked on hardware), **partial** (part of the behaviour is not implemented and is tracked as a task), **not verified**.

Test bench hardware: Android TV (Xiaomi) only, by decision Q-01. 

| # | Situation (§6) | Where verified | Status |
| :-- | :--- | :--- | :--- |
| 1 | Repeated press during switching | `ModeCoordinatorTests.Switch_requested_while_busy_is_ignored_and_detected_mode_does_not_overwrite_state`, `SwitchPipelineBehaviorTests.Second_switch_is_rejected_while_the_first_is_running`, `DashboardStateTests.Switching_shows_the_step_and_the_target_and_blocks_the_buttons`, `TrayViewModelTests.Mode_items_are_blocked_and_the_icon_animates_while_switching` | verified |
| 2 | Combination pressed, app not configured | `NotificationRulesTests.Combo_on_unconfigured_app_only_warns_and_throttles_to_once_per_five_seconds`, `ModeCoordinatorTests.Unconfigured_coordinator_refuses_to_switch` | verified |
| 3 | Combination recording | `ComboRecorderTests.Old_combo_does_not_trigger_while_recording`, `ComboRecorderTests.Commit_is_refused_with_fewer_than_two_buttons`, `ComboPanelTests.Record_starts_recording_with_the_done_button_disabled`, `ComboPanelTests.Old_combo_does_not_switch_the_mode_while_recording` | verified |
| 4 | Gamepad disconnected or went to sleep | `ComboDetectorTests.Disconnecting_the_pad_while_holding_cancels_the_trigger`, `ComboRecordingControllerTests.Losing_the_last_gamepad_cancels_the_recording`, `GamepadIndicatorViewModelTests` (the "Not connected" indicator). `WARN` and `INFO` logs are written by `SdlDeviceRegistry` | verified on fakes, SDL not checked on hardware |
| 5 | The selected display is not connected | `SwitchDisplaysTests.Switching_to_tv_aborts_before_any_change_when_the_tv_display_is_not_connected` | verified |
| 6 | `SetDisplayConfig` returned an error | `SwitchDisplaysTests.Display_fallback_is_a_warning_and_the_pipeline_continues`, `SwitchDisplaysTests.Failed_display_change_restores_the_snapshot_and_stops_the_pipeline`, `SwitchPipelineBehaviorTests.Hanging_display_change_is_aborted_by_the_global_limit_and_the_snapshot_is_restored`. The `DisplaySwitch.exe` fallback lives in `Platform.Display` | verified on fakes, CCD and `DisplaySwitch.exe` not checked on hardware |
| 7 | The audio device did not appear after the displays changed | `SwitchAudioAndSteamTests.Missing_audio_device_after_three_attempts_is_a_warning_and_steam_still_starts`, `SwitchAudioAndSteamTests.Switching_to_tv_retries_audio_lookup_every_second_until_the_device_appears` | verified |
| 8 | The TV does not respond over the network or WoL did not wake it | `SwitchToTvTests.Switching_to_tv_skips_hdmi_when_tv_does_not_respond`, `SwitchToTvTests.Switching_to_tv_wakes_the_tv_and_waits_for_boot_wait_when_it_does_not_respond`, `NotificationRulesTests.Unreachable_tv_raises_a_warning_toast_before_the_summary` | verified on fakes |
| 9 | The TV changed its IP (DHCP) | `RelocateTvTests.*` (pipeline step), `TvAddressRelocatorTests.*` (config update, key transfer, `WARN`), `TvDiscoveryServiceTests.*` | verified on fakes, real SSDP and mDNS answers were not recorded |
| 10 | Pairing rejected or timed out | `AdbPairingTests.Wrong_code_fails_pairing_and_does_not_try_to_connect`, `TvPairingViewModelTests.Rejected_pairing_stores_nothing_and_shows_an_error` | verified on fakes |
| 11 | Wrong ADB code or port | `SettingsValidatorTests.Adb_connect_port_must_be_in_range`, `SettingsValidatorTests.Adb_code_requires_pair_port`, `SettingsValidatorTests.Adb_code_must_be_exactly_six_digits`, `TvPairingViewModelTests.Android_code_without_a_pairing_port_is_rejected_before_any_request`, `TvPairingViewModelTests.Android_code_shorter_than_six_digits_is_rejected`, `SmartTvViewModelTests.Adb_fields_accept_only_digits_up_to_their_length` | verified |
| 12 | `adb.exe` is not installed | `AdbControlTests.Missing_custom_adb_executable_is_reported_as_not_installed`, `AdbControlTests.System_runner_reports_a_missing_executable_as_missing_adb`, `PlatformToolsInstallerTests.*`. `AdbToolsViewModelTests.*` (the panel with the license and the "Download" button, `AdbToolchainTests.*`) | verified on fakes, the download from `dl.google.com` was not checked |
| 14 | `steam.exe` not found | `SwitchAudioAndSteamTests.Missing_steam_executable_is_a_warning`, `NotificationRulesTests.Missing_steam_raises_an_error_toast`, `SettingsValidatorTests.Missing_or_wrong_steam_file_is_invalid_on_general_tab`. `NotificationToastActions` (the "Open settings" button in the toast, `ToastActionTests.*`) | verified |
| 15 | Manual change of the screen configuration (Win+P) | `ModeWatcherTests.Display_changes_are_reported_once_after_one_quiet_second`, `ModeWatcherTests.Display_change_is_logged_with_the_detected_mode` (`INFO` in the log, added by the audit), `ModeDetectorTests.*` | verified on fakes, `WM_DISPLAYCHANGE` not checked on hardware |
| 16 | `config.json` is corrupted | `ConfigStoreTests.Corrupt_config_is_restored_from_backup`, `ConfigStoreTests.Corrupt_config_and_backup_start_fresh_and_keep_broken_file`, `ConfigStoreTests.Config_with_wrong_value_type_is_treated_as_corrupt`, `ConfigStoreTests.Missing_config_with_valid_backup_is_restored` | verified |
| 17 | Repeated launch of the exe | Manual run: the second launch exits, the first instance's window appears (in `--minimized` mode there was no window before). `NamedPipeSingleInstance` was checked through the Sandbox (T-25). There is no automated test: it is a named `Mutex` and a process pipe | verified manually |
| 18 | Secrets could not be decrypted | `ConfigStoreTests.Undecryptable_secrets_are_reset_but_settings_survive` (reset, the other settings stay intact, `ConfigStore` writes `WARN`) | verified |
| 19 | Device names from the network containing markup | Code review: `XamlReader` is not used in the project, TV names go into `TextBlock.Text` through a binding, the only `Run` elements (`LogLineBuilder`) take strings as plain text. No automated test | verified by code review |

## Defects found

* Row 13: the pairing was not reset and there was no toast. **Fixed** (`TvPairingRevoker`, `NotificationTopic.TvPairingLost`).
* Row 15: a change of the screen layout did not write `INFO` to the log. **Fixed** (`ModeWatcher`).
* Row 12: there was no Platform-Tools download from the UI. **Fixed** (T-56, an embedded panel instead of a modal dialog).
* Row 14: the toast had no "Open settings" button. **Fixed** (T-55).
