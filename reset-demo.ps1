# SmartCabRoster Demo Reset Script
Write-Host ""
Write-Host "🔄 Resetting SmartCabRoster Demo Data..." -ForegroundColor Cyan
Write-Host ""

# Reset bookings
Write-Host "📋 Resetting bookings to Pending status..." -ForegroundColor Yellow
"Id,EmployeeId,BookingDate,PickupAddress,PickupLatitude,PickupLongitude,Status,CreatedAt
1,1,07/15/2026 00:00:00,`"123 MG Road, Bangalore - 560001`",12.9716,77.5946,Pending,07/14/2026 10:30:00
2,2,07/15/2026 00:00:00,`"456 Residency Road, Bangalore - 560025`",12.9779,77.6102,Pending,07/14/2026 11:00:00
3,3,07/15/2026 00:00:00,`"789 Indiranagar, Bangalore - 560038`",12.9784,77.6408,Pending,07/14/2026 11:30:00
4,4,07/15/2026 00:00:00,`"321 Koramangala, Bangalore - 560034`",12.9279,77.6271,Pending,07/14/2026 12:00:00
5,5,07/15/2026 00:00:00,`"654 Whitefield, Bangalore - 560066`",12.9698,77.7499,Pending,07/14/2026 12:30:00
6,6,07/15/2026 00:00:00,`"987 HSR Layout, Bangalore - 560102`",12.9121,77.6446,Pending,07/14/2026 13:00:00
7,7,07/15/2026 00:00:00,`"147 Jayanagar, Bangalore - 560041`",12.925,77.5838,Pending,07/14/2026 13:30:00
8,8,07/15/2026 00:00:00,`"258 Malleswaram, Bangalore - 560003`",13.0006,77.5706,Pending,07/14/2026 14:00:00
9,9,07/15/2026 00:00:00,`"369 Rajajinagar, Bangalore - 560010`",12.9916,77.5545,Pending,07/14/2026 14:30:00
10,10,07/15/2026 00:00:00,`"741 Electronic City, Bangalore - 560100`",12.8456,77.6632,Pending,07/14/2026 15:00:00
11,11,07/15/2026 00:00:00,`"852 BTM Layout, Bangalore - 560076`",12.9165,77.6101,Pending,07/14/2026 15:30:00
12,12,07/15/2026 00:00:00,`"963 Banashankari, Bangalore - 560070`",12.9252,77.5468,Pending,07/14/2026 16:00:00
13,13,07/15/2026 00:00:00,`"123 MG Road, Bangalore - 560001`",12.9716,77.5946,Pending,07/14/2026 16:30:00
14,14,07/15/2026 00:00:00,`"456 Residency Road, Bangalore - 560025`",12.9779,77.6102,Pending,07/14/2026 17:00:00" | Out-File -FilePath "SmartCabRoster\Data\CSV\bookings.csv" -Encoding UTF8 -NoNewline

# Clear assignments  
Write-Host "🗑️  Clearing route assignments..." -ForegroundColor Yellow
"Id,BookingId,CabId,DriverId,PickupTime,PickupOrder,EstimatedDistance,RouteDate,Status" | Out-File -FilePath "SmartCabRoster\Data\CSV\assignments.csv" -Encoding UTF8 -NoNewline

Write-Host ""
Write-Host "✅ Demo Data Reset Complete!" -ForegroundColor Green
Write-Host ""
Write-Host "   ✓ 14 bookings set to Pending status" -ForegroundColor Gray
Write-Host "   ✓ Route assignments cleared" -ForegroundColor Gray
Write-Host ""
Write-Host "🚀 Ready for next AI optimization demo!" -ForegroundColor Cyan
