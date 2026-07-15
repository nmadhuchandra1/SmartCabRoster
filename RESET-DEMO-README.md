# 🔄 Demo Reset Instructions

## Quick Reset

Run this command from the project root folder:

```powershell
.\reset-demo.ps1
```

## What It Does

The script resets your SmartCabRoster demo to a clean state:

1. ✅ Sets all 14 bookings back to **"Pending"** status
2. ✅ Clears all route **assignments**
3. ✅ Prepares the app for a fresh AI optimization run

## When to Use

- **Between Demo Runs** - After showing the optimization to different judges
- **Before Presentation** - To ensure a clean starting state
- **After Testing** - To reset after practice runs
- **If Something Goes Wrong** - To get back to a known good state

## Manual Reset (Alternative)

If you prefer to run commands manually, use this from the `SmartCabRoster` directory:

```powershell
@'
Id,EmployeeId,BookingDate,PickupAddress,PickupLatitude,PickupLongitude,Status,CreatedAt
1,1,07/15/2026 00:00:00,"123 MG Road, Bangalore - 560001",12.9716,77.5946,Pending,07/14/2026 10:30:00
2,2,07/15/2026 00:00:00,"456 Residency Road, Bangalore - 560025",12.9779,77.6102,Pending,07/14/2026 11:00:00
3,3,07/15/2026 00:00:00,"789 Indiranagar, Bangalore - 560038",12.9784,77.6408,Pending,07/14/2026 11:30:00
4,4,07/15/2026 00:00:00,"321 Koramangala, Bangalore - 560034",12.9279,77.6271,Pending,07/14/2026 12:00:00
5,5,07/15/2026 00:00:00,"654 Whitefield, Bangalore - 560066",12.9698,77.7499,Pending,07/14/2026 12:30:00
6,6,07/15/2026 00:00:00,"987 HSR Layout, Bangalore - 560102",12.9121,77.6446,Pending,07/14/2026 13:00:00
7,7,07/15/2026 00:00:00,"147 Jayanagar, Bangalore - 560041",12.925,77.5838,Pending,07/14/2026 13:30:00
8,8,07/15/2026 00:00:00,"258 Malleswaram, Bangalore - 560003",13.0006,77.5706,Pending,07/14/2026 14:00:00
9,9,07/15/2026 00:00:00,"369 Rajajinagar, Bangalore - 560010",12.9916,77.5545,Pending,07/14/2026 14:30:00
10,10,07/15/2026 00:00:00,"741 Electronic City, Bangalore - 560100",12.8456,77.6632,Pending,07/14/2026 15:00:00
11,11,07/15/2026 00:00:00,"852 BTM Layout, Bangalore - 560076",12.9165,77.6101,Pending,07/14/2026 15:30:00
12,12,07/15/2026 00:00:00,"963 Banashankari, Bangalore - 560070",12.9252,77.5468,Pending,07/14/2026 16:00:00
13,13,07/15/2026 00:00:00,"123 MG Road, Bangalore - 560001",12.9716,77.5946,Pending,07/14/2026 16:30:00
14,14,07/15/2026 00:00:00,"456 Residency Road, Bangalore - 560025",12.9779,77.6102,Pending,07/14/2026 17:00:00
'@ | Out-File Data\CSV\bookings.csv -Encoding UTF8 -NoNewline

@'
Id,BookingId,CabId,DriverId,PickupTime,PickupOrder,EstimatedDistance,RouteDate,Status
'@ | Out-File Data\CSV\assignments.csv -Encoding UTF8 -NoNewline
```

## Demo Workflow

1. **Reset Data** → Run `.\reset-demo.ps1`
2. **Start Demo** → Navigate to Admin → AI Route Plan
3. **Show Data** → Point out 14 pending bookings, 7 cabs, 7 drivers
4. **Run AI** → Click "Generate Optimized Routes"
5. **Show Results** → Explain K-means clustering + TSP algorithms
6. **Switch Views** → Show Driver dashboard and Employee dashboard
7. **Repeat** → Run reset script for next demo

## Troubleshooting

**Script won't run?**
- Make sure you're in the project root directory (`SmartCabRoster` folder)
- You may need to enable script execution: `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser`

**Still seeing confirmed bookings?**
- Refresh the browser page (Ctrl+F5)
- The app reads from CSV files, browser might cache old data

**No results after clicking Generate Routes?**
- Check that app is running (`dotnet run` in SmartCabRoster/SmartCabRoster directory)
- Verify bookings.csv has "Pending" status (not "Confirmed")

---

**Good luck with your hackathon! 🏆**
