param([string]$BaseUrl = "http://localhost:5126")

$passed = 0
$failed = 0
$tests = @(
    @{Path="/"; Expect="欢迎使用座位预约系统"}
    @{Path="/Home/Privacy"; Expect="隐私政策"}
    @{Path="/Seats"; Expect="座位列表"}
    @{Path="/Bookings/MyBookings"; Expect="我的预约"}
    @{Path="/Admin/Login"; Expect="管理员登录"}
)

Write-Host "===== Smoke Test =====" -ForegroundColor Cyan

foreach ($t in $tests) {
    $url = "$BaseUrl$($t.Path)"
    try {
        $resp = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 10
        $match = $resp.Content -match $t.Expect
        if ($resp.StatusCode -eq 200 -and $match) {
            Write-Host "  PASS $($t.Path)" -ForegroundColor Green
            $passed++
        } else {
            Write-Host "  FAIL $($t.Path) (status=$($resp.StatusCode))" -ForegroundColor Red
            $failed++
        }
    } catch {
        Write-Host "  FAIL $($t.Path) (exception: $_ )" -ForegroundColor Red
        $failed++
    }
}

Write-Host ""
Write-Host "===== Results =====" -ForegroundColor Cyan
Write-Host "PASS: $passed  FAIL: $failed  TOTAL: $($passed + $failed)"
if ($failed -eq 0) { Write-Host "ALL PASSED" -ForegroundColor Green }
else { Write-Host "SOME FAILED" -ForegroundColor Red }
