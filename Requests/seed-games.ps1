$baseUrl = "https://localhost:7197"
$email = "test@example.com"
$password = "Password123!"
 
# Ignore SSL certificate errors (dev only)
add-type @"
    using System.Net;
    using System.Security.Cryptography.X509Certificates;
    public class TrustAllCertsPolicy : ICertificatePolicy {
        public bool CheckValidationResult(
            ServicePoint srvPoint, X509Certificate certificate,
            WebRequest request, int certificateProblem) {
            return true;
        }
    }
"@
[System.Net.ServicePointManager]::CertificatePolicy = New-Object TrustAllCertsPolicy
 
# Login and get cookie
Write-Host "Logging in..." -ForegroundColor Cyan
$loginBody = '{"email":"test@example.com","password":"Password123!"}'
$session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
 
try {
    $login = Invoke-WebRequest -Uri "$baseUrl/auth/login" `
        -Method POST `
        -ContentType "application/json" `
        -Body $loginBody `
        -WebSession $session
    Write-Host "Login successful" -ForegroundColor Green
} catch {
    Write-Host "Login failed: $_" -ForegroundColor Red
    exit
}
 
# Games to seed
$games = @(
    @{
        igdbId = 7346
        title = "The Legend of Zelda: Breath of the Wild"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co3p2d.jpg"
        releasedAt = "2017-03-03"
        status = "Completed"
        rating = 10
        playtimeMinutes = 3600
        notes = "One of the best games ever made."
        startedAt = "2021-01-01"
        completedAt = "2021-03-15"
    },
    @{
        igdbId = 25076
        title = "Red Dead Redemption 2"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1q1f.jpg"
        releasedAt = "2018-10-26"
        status = "Completed"
        rating = 9
        playtimeMinutes = 5400
        notes = "An absolute masterpiece."
        startedAt = "2020-06-01"
        completedAt = "2020-09-20"
    },
    @{
        igdbId = 1942
        title = "The Witcher 3: Wild Hunt"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1wyy.jpg"
        releasedAt = "2015-05-19"
        status = "Playing"
        rating = 9
        playtimeMinutes = 2400
        notes = "Incredible world and story."
        startedAt = "2023-01-10"
        completedAt = $null
    },
    @{
        igdbId = 11133
        title = "Dark Souls III"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1vcn.jpg"
        releasedAt = "2016-03-24"
        status = "Completed"
        rating = 8
        playtimeMinutes = 1800
        notes = "Brutal but fair."
        startedAt = "2022-03-01"
        completedAt = "2022-05-10"
    },
    @{
        igdbId = 119133
        title = "Elden Ring"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co4jni.jpg"
        releasedAt = "2022-02-25"
        status = "Dropped"
        rating = 7
        playtimeMinutes = 900
        notes = "Too hard for me right now."
        startedAt = "2022-03-01"
        completedAt = $null
    },
    @{
        igdbId = 1877
        title = "Cyberpunk 2077"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co4hk6.jpg"
        releasedAt = "2020-12-10"
        status = "Completed"
        rating = 8
        playtimeMinutes = 3000
        notes = "Much better after patches."
        startedAt = "2022-01-01"
        completedAt = "2022-02-20"
    },
    @{
        igdbId = 37663
        title = "God of War"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1tmu.jpg"
        releasedAt = "2018-04-20"
        status = "Completed"
        rating = 10
        playtimeMinutes = 1500
        notes = "Perfect game."
        startedAt = "2021-06-01"
        completedAt = "2021-06-20"
    },
    @{
        igdbId = 107781
        title = "Hades"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co2xt6.jpg"
        releasedAt = "2020-09-17"
        status = "Playing"
        rating = 9
        playtimeMinutes = 1200
        notes = "Incredibly addictive."
        startedAt = "2023-05-01"
        completedAt = $null
    },
    @{
        igdbId = 27789
        title = "Hollow Knight"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1rgi.jpg"
        releasedAt = "2017-02-24"
        status = "OnHold"
        rating = 8
        playtimeMinutes = 600
        notes = "Need to get back to this."
        startedAt = "2022-08-01"
        completedAt = $null
    },
    @{
        igdbId = 17000
        title = "Stardew Valley"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1sdc.jpg"
        releasedAt = "2016-02-26"
        status = "PlanToPlay"
        rating = $null
        playtimeMinutes = 0
        notes = $null
        startedAt = $null
        completedAt = $null
    },
    @{
        igdbId = 1020
        title = "Grand Theft Auto V"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co2lbd.jpg"
        releasedAt = "2013-09-17"
        status = "Completed"
        rating = 7
        playtimeMinutes = 2100
        notes = "Classic."
        startedAt = "2019-01-01"
        completedAt = "2019-04-01"
    },
    @{
        igdbId = 1716
        title = "Minecraft"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co49x5.jpg"
        releasedAt = "2011-11-18"
        status = "Playing"
        rating = 8
        playtimeMinutes = 10000
        notes = "Never gets old."
        startedAt = "2012-01-01"
        completedAt = $null
    },
    @{
        igdbId = 119388
        title = "God of War Ragnarok"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co5s5v.jpg"
        releasedAt = "2022-11-09"
        status = "Completed"
        rating = 10
        playtimeMinutes = 1800
        notes = "Even better than the first."
        startedAt = "2022-11-10"
        completedAt = "2022-12-01"
    },
    @{
        igdbId = 101204
        title = "Sekiro: Shadows Die Twice"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1sxz.jpg"
        releasedAt = "2019-03-22"
        status = "Dropped"
        rating = 6
        playtimeMinutes = 480
        notes = "Too punishing."
        startedAt = "2021-09-01"
        completedAt = $null
    },
    @{
        igdbId = 113360
        title = "Persona 5 Royal"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1pio.jpg"
        releasedAt = "2020-10-21"
        status = "Completed"
        rating = 10
        playtimeMinutes = 7200
        notes = "Best JRPG I ever played."
        startedAt = "2021-04-01"
        completedAt = "2021-08-15"
    },
    @{
        igdbId = 119171
        title = "Baldur" + "'" + "s Gate 3"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co6ly7.jpg"
        releasedAt = "2023-08-03"
        status = "Playing"
        rating = 10
        playtimeMinutes = 4200
        notes = "Generation defining RPG."
        startedAt = "2023-08-05"
        completedAt = $null
    },
    @{
        igdbId = 142606
        title = "Mass Effect Legendary Edition"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co2wea.jpg"
        releasedAt = "2021-05-14"
        status = "Completed"
        rating = 9
        playtimeMinutes = 9000
        notes = "Best trilogy in gaming history."
        startedAt = "2021-05-15"
        completedAt = "2021-10-01"
    },
    @{
        igdbId = 292
        title = "Half-Life 2"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1wkb.jpg"
        releasedAt = "2004-11-16"
        status = "Completed"
        rating = 9
        playtimeMinutes = 720
        notes = "Revolutionary."
        startedAt = "2020-01-01"
        completedAt = "2020-01-10"
    },
    @{
        igdbId = 729
        title = "Portal 2"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co2l7z.jpg"
        releasedAt = "2011-04-19"
        status = "Completed"
        rating = 10
        playtimeMinutes = 540
        notes = "Genius puzzle design."
        startedAt = "2020-02-01"
        completedAt = "2020-02-05"
    },
    @{
        igdbId = 28187
        title = "Horizon Zero Dawn"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1nc7.jpg"
        releasedAt = "2017-02-28"
        status = "Completed"
        rating = 8
        playtimeMinutes = 1800
        notes = "Stunning world design."
        startedAt = "2020-05-01"
        completedAt = "2020-06-10"
    },
    @{
        igdbId = 113193
        title = "Ghost of Tsushima"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1z0o.jpg"
        releasedAt = "2020-07-17"
        status = "Completed"
        rating = 9
        playtimeMinutes = 2100
        notes = "Beautiful and relaxing."
        startedAt = "2020-08-01"
        completedAt = "2020-09-01"
    },
    @{
        igdbId = 119267
        title = "Celeste"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1nqa.jpg"
        releasedAt = "2018-01-25"
        status = "Completed"
        rating = 9
        playtimeMinutes = 600
        notes = "Perfect platformer."
        startedAt = "2021-11-01"
        completedAt = "2021-11-20"
    },
    @{
        igdbId = 103298
        title = "Disco Elysium"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1sfj.jpg"
        releasedAt = "2019-10-15"
        status = "PlanToPlay"
        rating = $null
        playtimeMinutes = 0
        notes = "Everyone says it" + "'" + "s incredible."
        startedAt = $null
        completedAt = $null
    },
    @{
        igdbId = 101608
        title = "Death Stranding"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co1vmk.jpg"
        releasedAt = "2019-11-08"
        status = "OnHold"
        rating = 7
        playtimeMinutes = 900
        notes = "Weird but fascinating."
        startedAt = "2022-06-01"
        completedAt = $null
    },
    @{
        igdbId = 154238
        title = "Forza Horizon 5"
        coverUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/co3ofx.jpg"
        releasedAt = "2021-11-09"
        status = "Playing"
        rating = 8
        playtimeMinutes = 1500
        notes = "Best racing game."
        startedAt = "2021-11-10"
        completedAt = $null
    }
)
 
# Send each game
$success = 0
$skipped = 0
$failed = 0
 
foreach ($game in $games) {
    $body = $game | ConvertTo-Json -Depth 3
 
    try {
        $response = Invoke-WebRequest -Uri "$baseUrl/usergames" `
            -Method POST `
            -ContentType "application/json" `
            -Body $body `
            -WebSession $session `
            -ErrorAction Stop
 
        Write-Host "Added: $($game.title)" -ForegroundColor Green
        $success++
    } catch {
        $statusCode = $_.Exception.Response.StatusCode.value__
        if ($statusCode -eq 409) {
            Write-Host "Skipped (already exists): $($game.title)" -ForegroundColor Yellow
            $skipped++
        } else {
            Write-Host "Failed: $($game.title) - Status: $statusCode" -ForegroundColor Red
            $failed++
        }
    }
}
 
Write-Host ""
Write-Host "Done! Added: $success | Skipped: $skipped | Failed: $failed" -ForegroundColor Cyan