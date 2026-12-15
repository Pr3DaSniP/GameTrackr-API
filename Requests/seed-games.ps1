# Seed de jeux pour GameTrackr (API derriere nginx, Docker)
# Prerequis : docker compose up lance, et le compte ci-dessous deja cree.

$baseUrl  = "http://localhost/api"
$email    = "test@example.com"
$password = "Password123!"

# --- Connexion -------------------------------------------------------------
Write-Host "Logging in..." -ForegroundColor Cyan
$loginBody = @{ email = $email; password = $password } | ConvertTo-Json
$session = New-Object Microsoft.PowerShell.Commands.WebRequestSession

try {
    $login = Invoke-WebRequest -Uri "$baseUrl/auth/login" `
        -Method POST `
        -ContentType "application/json" `
        -Body $loginBody `
        -WebSession $session `
        -UseBasicParsing
} catch {
    Write-Host "Login failed: $_" -ForegroundColor Red
    exit
}

# Le cookie auth_token est Secure : PowerShell ne le renvoie pas en HTTP.
# On le recree a la main, sans cet attribut.
$setCookie = $login.Headers["Set-Cookie"] -join ";"
if ($setCookie -match "auth_token=([^;]+)") {
    $cookie = New-Object System.Net.Cookie("auth_token", $Matches[1], "/", "localhost")
    $session.Cookies.Add($cookie)
    Write-Host "Login successful" -ForegroundColor Green
} else {
    Write-Host "Cookie auth_token introuvable dans la reponse" -ForegroundColor Red
    exit
}

# --- Outils ----------------------------------------------------------------
# "2017-03-03" -> "2017-03-03T00:00:00Z" (PostgreSQL veut des dates en UTC)
function To-Utc($date) {
    if ($date) { return "${date}T00:00:00Z" }
    return $null
}

function Game($igdbId, $title, $coverId, $releasedAt, $status, $rating,
              $playtimeMinutes, $notes, $startedAt, $completedAt) {
    return @{
        igdbId          = $igdbId
        title           = $title
        coverUrl        = "https://images.igdb.com/igdb/image/upload/t_cover_big/$coverId.jpg"
        releasedAt      = To-Utc $releasedAt
        status          = $status
        rating          = $rating
        playtimeMinutes = $playtimeMinutes
        notes           = $notes
        startedAt       = To-Utc $startedAt
        completedAt     = To-Utc $completedAt
    }
}

# --- Jeux a ajouter --------------------------------------------------------
# Ordre : igdbId, titre, id de couverture IGDB, sortie, statut, note,
#         minutes jouees, notes, debut, fin
$games = @(
    (Game 7346   "The Legend of Zelda: Breath of the Wild" "co3p2d" "2017-03-03" "Completed"  10 3600  "One of the best games ever made."  "2021-01-01" "2021-03-15"),
    (Game 25076  "Red Dead Redemption 2"                   "co1q1f" "2018-10-26" "Completed"  9  5400  "An absolute masterpiece."         "2020-06-01" "2020-09-20"),
    (Game 1942   "The Witcher 3: Wild Hunt"                "co1wyy" "2015-05-19" "Playing"    9  2400  "Incredible world and story."      "2023-01-10" $null),
    (Game 11133  "Dark Souls III"                          "co1vcn" "2016-03-24" "Completed"  8  1800  "Brutal but fair."                  "2022-03-01" "2022-05-10"),
    (Game 119133 "Elden Ring"                              "co4jni" "2022-02-25" "Dropped"    7  900   "Too hard for me right now."       "2022-03-01" $null),
    (Game 1877   "Cyberpunk 2077"                          "co4hk6" "2020-12-10" "Completed"  8  3000  "Much better after patches."       "2022-01-01" "2022-02-20"),
    (Game 37663  "God of War"                              "co1tmu" "2018-04-20" "Completed"  10 1500  "Perfect game."                     "2021-06-01" "2021-06-20"),
    (Game 107781 "Hades"                                   "co2xt6" "2020-09-17" "Playing"    9  1200  "Incredibly addictive."             "2023-05-01" $null),
    (Game 27789  "Hollow Knight"                           "co1rgi" "2017-02-24" "OnHold"     8  600   "Need to get back to this."        "2022-08-01" $null),
    (Game 17000  "Stardew Valley"                          "co1sdc" "2016-02-26" "PlanToPlay" $null 0  $null                              $null        $null),
    (Game 1020   "Grand Theft Auto V"                      "co2lbd" "2013-09-17" "Completed"  7  2100  "Classic."                          "2019-01-01" "2019-04-01"),
    (Game 1716   "Minecraft"                               "co49x5" "2011-11-18" "Playing"    8  10000 "Never gets old."                   "2012-01-01" $null),
    (Game 119388 "God of War Ragnarok"                     "co5s5v" "2022-11-09" "Completed"  10 1800  "Even better than the first."       "2022-11-10" "2022-12-01"),
    (Game 101204 "Sekiro: Shadows Die Twice"               "co1sxz" "2019-03-22" "Dropped"    6  480   "Too punishing."                   "2021-09-01" $null),
    (Game 113360 "Persona 5 Royal"                         "co1pio" "2020-10-21" "Completed"  10 7200  "Best JRPG I ever played."          "2021-04-01" "2021-08-15"),
    (Game 119171 "Baldur's Gate 3"                         "co6ly7" "2023-08-03" "Playing"    10 4200  "Generation defining RPG."          "2023-08-05" $null),
    (Game 142606 "Mass Effect Legendary Edition"           "co2wea" "2021-05-14" "Completed"  9  9000  "Best trilogy in gaming history."   "2021-05-15" "2021-10-01"),
    (Game 292    "Half-Life 2"                             "co1wkb" "2004-11-16" "Completed"  9  720   "Revolutionary."                   "2020-01-01" "2020-01-10"),
    (Game 729    "Portal 2"                                "co2l7z" "2011-04-19" "Completed"  10 540   "Genius puzzle design."             "2020-02-01" "2020-02-05"),
    (Game 28187  "Horizon Zero Dawn"                       "co1nc7" "2017-02-28" "Completed"  8  1800  "Stunning world design."           "2020-05-01" "2020-06-10"),
    (Game 113193 "Ghost of Tsushima"                       "co1z0o" "2020-07-17" "Completed"  9  2100  "Beautiful and relaxing."           "2020-08-01" "2020-09-01"),
    (Game 119267 "Celeste"                                 "co1nqa" "2018-01-25" "Completed"  9  600   "Perfect platformer."               "2021-11-01" "2021-11-20"),
    (Game 103298 "Disco Elysium"                           "co1sfj" "2019-10-15" "PlanToPlay" $null 0  "Everyone says it's incredible."   $null        $null),
    (Game 101608 "Death Stranding"                         "co1vmk" "2019-11-08" "OnHold"     7  900   "Weird but fascinating."            "2022-06-01" $null),
    (Game 154238 "Forza Horizon 5"                         "co3ofx" "2021-11-09" "Playing"    8  1500  "Best racing game."                 "2021-11-10" $null)
)

# --- Envoi -----------------------------------------------------------------
$success = 0
$skipped = 0
$failed  = 0

foreach ($game in $games) {
    $body = $game | ConvertTo-Json -Depth 3

    try {
        Invoke-WebRequest -Uri "$baseUrl/usergames" `
            -Method POST `
            -ContentType "application/json" `
            -Body $body `
            -WebSession $session `
            -UseBasicParsing `
            -ErrorAction Stop | Out-Null

        Write-Host "Added: $($game.title)" -ForegroundColor Green
        $success++
    } catch {
        $statusCode = $_.Exception.Response.StatusCode.value__
        if ($statusCode -eq 409) {
            Write-Host "Skipped (already exists): $($game.title)" -ForegroundColor Yellow
            $skipped++
        } else {
            Write-Host "Failed: $($game.title) - Status: $statusCode" -ForegroundColor Red
            if ($_.ErrorDetails.Message) {
                Write-Host "  $($_.ErrorDetails.Message)" -ForegroundColor DarkRed
            }
            $failed++
        }
    }
}

Write-Host ""
Write-Host "Done! Added: $success | Skipped: $skipped | Failed: $failed" -ForegroundColor Cyan