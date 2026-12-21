# UI Redesign Progress

Branch: `ui/redesign` (from `fix/phase1`)

- [ ] Step 1: Theme foundation (`UI/Theme.cs`, `UI/Controls/*`)
- [ ] Step 2: Shell (`Form3`)
- [ ] Step 3: Login (`Form1`) and Register (`Form2`)
- [ ] Step 4: Dashboard (`UserControl1` + `Services/DashboardService.cs`)
- [ ] Step 5: Products (`UserControl2`), Add Product (`addproduct`), Stock (`stock`)
- [ ] Step 6: Sell (`sell`)
- [ ] Step 7: Invoices (`Invoice`), Ledger (`Ledger`), Customer Ledger (`overall`), Update Ledger (`upledger`)
- [ ] Step 8: Cleanup and consistency pass
- [ ] Final: `design/REDESIGN_RESULT.md`

Notes:
- GUI could not be launched: `Form1_Load` / `Form2_Load` ping the database on startup and the only configured database is `AP_Project`, which must not be used. All visual checks are UNVERIFIED.
- Build command: `"$USERPROFILE/.dotnet-sdk8/dotnet.exe" build "WinFormsApp2.csproj" -v minimal`
