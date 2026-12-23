# Scheduling

Run nightly QA in silent mode when the owner is away:
```
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools\nightly_qa.ps1
```
Schedule with Windows Task Scheduler (run only when user is logged on or not, as needed).

For a fully isolated clean-install test, use Windows Sandbox or a Hyper-V/VirtualBox VM.
Note: Windows Sandbox requires Windows 10/11 Pro or Enterprise. I could not verify the edition of this PC.