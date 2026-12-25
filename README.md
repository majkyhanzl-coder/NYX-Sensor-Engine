# NYX Sensor Engine

Independent Windows x64 sensor reader. Version 0.1.0 is a source preview.
The program requests temperatures, clocks, power, voltages, fan speeds and
utilization from LibreHardwareMonitor. No NYX Service Pro installation,
account or network service is required. No repairs, driver installation or
automatic elevation. Reading storage sensors may wake drives.

## Build and test

On Windows x64 with .NET Framework 4.8 and the Framework64 C# compiler,
run `build.cmd` from a clean checkout, then `.\test.ps1` in PowerShell
if allowed by local policy. CI builds only the unsigned executable and runs
smoke tests without hardware. No secrets or signing keys are needed.
If local policy blocks a file, stop and consult the administrator.

## Run independently

Use a clean trusted directory protected against modification by other users.
Obtain [LibreHardwareMonitor v0.9.6](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases/tag/v0.9.6)
separately. Verify the official LibreHardwareMonitor.zip against the release
asset SHA-256 digest. Place the root DLLs from that archive alongside
out/NyxSensors.exe. If present, copy LibreHardwareMonitor.exe.config as
NyxSensors.exe.config there. Never mix DLLs from other sources.
Use a standard user account. Some sensors may be unavailable due to
permissions, drivers or hardware support. This preview is not for elevated use.

From Command Prompt, run `out\NyxSensors.exe --json` to print one UTF-8
snapshot. For a file, use `out\NyxSensors.exe --json > sample.json`.
A first reading may be null. Missing values are not zero. Exit codes are
0 for success, 2 for invalid arguments, 3 for collection errors and 4 for
a shared memory error. See [protocol](PROTOCOL.md).

## Code signing policy

Unsigned. No approval or endorsement from SignPath Foundation is claimed.
Only the executable built from this repository is proposed for signing.
External DLLs, drivers and the separate proprietary Windows client are excluded.
Initial author, committer, reviewer and signing approver: [@majkyhanzl-coder](https://github.com/majkyhanzl-coder).
There is no independent second reviewer at present. See the [release checklist](RELEASING.md).
One intended consumer is a separately distributed proprietary PC service
application. Its sources, installers and updates are outside this project
and outside any signing request. The reader works independently via JSON.
Review outside contributions including workflow changes before merging.
Require explicit human approval for each release. Publish the release commit,
SHA-256 and a link to this policy with each release.

## Privacy and licensing

The reader sends no telemetry to remote servers. Hardware model names,
sensor names, UTC time and readings go to standard output or local shared
memory. Protect saved snapshots. Check the upstream project and drivers
before use. Network access by the engine is not required.
Engine source is under [MPL 2.0](LICENSE). LibreHardwareMonitor is separately
distributed under MPL 2.0 with additional third-party notices. Review
[upstream terms](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor)
before bundling dependencies. No upstream binaries are included.

## Uninstall

Stop the client, allow the reader to exit, then remove the dedicated engine folder and any saved snapshots you no longer need. No service is installed.
