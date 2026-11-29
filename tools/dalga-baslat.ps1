# Storky - Gemini seritlerini baslatir (Antigravity CLI / agy, headless)
# Kullanim (ana repo klasorunde):
#   powershell -File tools\dalga-baslat.ps1 -Dalga 3            -> motoru gemini-* olan tum seritleri baslatir
#   powershell -File tools\dalga-baslat.ps1 -Dalga 3 -Inceleme  -> Neon capraz incelemesini baslatir
# Her serit ayri pencerede calisir; cikti .orkestra\dalga-NN\loglar\ altina yazilir.

param(
    [Parameter(Mandatory = $true)][int]$Dalga,
    [switch]$Inceleme
)

# --- Ayarlar (KURULUM 4. adimda 'agy --help' ciktisina gore dogrulanir) ---
# agy 1.5.x --help ile dogrulandi: -p, --model, --mode
# --mode accept-edits: dosya duzenlemeleri onaysiz, terminal komutlari otomatik onaylanmaz (guvenli).
# --dangerously-skip-permissions KULLANILMAZ.
$Ayar = @{
    ModelBayragi  = "--model"
    OtomatikOnay  = "--mode accept-edits"
    # 'agy models' ile dogrulandi (28.11.2026). Efor model kimliginin icinde.
    Hydrogen      = "gemini-4-hydrogen-medium"
    Neon          = "gemini-4-neon-high"
}

$ErrorActionPreference = "Stop"
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$nn       = "{0:D2}" -f $Dalga
$kok      = (git rev-parse --show-toplevel).Trim()
$dalgaDir = Join-Path $kok ".orkestra\dalga-$nn"
$logDir   = Join-Path $dalgaDir "loglar"
$wtKok    = Join-Path (Split-Path $kok -Parent) "Storky-wt"

if (-not (Test-Path $dalgaDir)) { Write-Error "Dalga klasoru yok: $dalgaDir"; exit 1 }
if (-not (Get-Command agy -ErrorAction SilentlyContinue)) { Write-Error "agy bulunamadi. Antigravity CLI kurulu mu?"; exit 1 }
New-Item -ItemType Directory -Force -Path $logDir | Out-Null

function Baslat([string]$Ad, [string]$Klasor, [string]$Model, [string]$Istem) {
    # Komut, tirnak sorunlarini onlemek icin -EncodedCommand ile yeni pencereye aktarilir.
    $log = Join-Path $logDir "$Ad.log"
    $q = { param($t) $t -replace "'", "''" }
    $onayBayrak = ""
    if ($Ayar.OtomatikOnay) { $onayBayrak = $Ayar.OtomatikOnay }
    $alt = @"
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
Set-Location -LiteralPath '$(& $q $Klasor)'
`$istem = @'
$Istem
'@
& agy -p `$istem $($Ayar.ModelBayragi) $Model $onayBayrak 2>&1 | Tee-Object -FilePath '$(& $q $log)'
Write-Host ''
Write-Host 'Serit $Ad bitti. Bu pencereyi kapatabilirsin.'
"@
    $kodlu = [Convert]::ToBase64String([System.Text.Encoding]::Unicode.GetBytes($alt))
    Start-Process powershell -ArgumentList "-NoExit", "-ExecutionPolicy", "Bypass", "-EncodedCommand", $kodlu | Out-Null
    Write-Host "  -> $Ad baslatildi ($Model) : $Klasor"
}

# --- Neon capraz incelemesi ---
if ($Inceleme) {
    $diff = Join-Path $logDir "dalga-$nn.diff"
    git -C $kok diff "main...dalga/$nn" | Out-File -FilePath $diff -Encoding utf8
    $istem = "GEMINI.md ve AGENTS.md kurallarini oku. Dalga $nn incelemesi: .orkestra/dalga-$nn/loglar/dalga-$nn.diff dosyasindaki degisiklikleri incele (git komutu calistirma). Hatalari, performans risklerini (Update icinde bellek ayirma, her kare Find/GetComponent), sozlesmeye (.orkestra/dalga-$nn/sozlesme.md) aykiriliklari dosya:satir ile onem sirasina gore yaz. Kod degistirme. Sonucu .orkestra/dalga-$nn/raporlar/neon-inceleme.md dosyasina yaz."
    Write-Host "Dalga $nn Neon incelemesi baslatiliyor..."
    Baslat "neon-inceleme" $kok $Ayar.Neon $istem
    exit 0
}

# --- Gemini seritleri ---
$seritler = Get-ChildItem $dalgaDir -Filter "*.md" | Where-Object { $_.BaseName -match '^[A-Z]$' }
$sayac = 0
foreach ($f in $seritler) {
    $metin = Get-Content $f.FullName -Raw -Encoding UTF8
    if ($metin -notmatch 'Motor:\*\*\s*(gemini-[a-z]+)') { continue }
    $motor = $Matches[1]
    $harf  = $f.BaseName
    $model = if ($motor -eq "gemini-neon") { $Ayar.Neon } else { $Ayar.Hydrogen }
    $wt    = Join-Path $wtKok "d$nn-$harf"
    if (-not (Test-Path $wt)) { Write-Warning "Worktree yok, atlandi: $wt (Sef'e bildir)"; continue }
    $istem = "GEMINI.md ve AGENTS.md kurallarini oku ve uygula. Gorevin: .orkestra/dalga-$nn/$harf.md dosyasi. Once ayni klasordeki sozlesme.md dosyasini oku. Yalnizca gorev dosyandaki 'Sahip oldugun yollar' listesindeki dosyalara dokun. Bitince raporunu .orkestra/dalga-$nn/raporlar/$harf.md dosyasina yaz. Git komutu calistirma, commit atma; commit'i Sef yapar."
    Baslat "serit-$harf" $wt $model $istem
    $sayac++
}

if ($sayac -eq 0) { Write-Host "Bu dalgada Gemini seridi yok." }
else { Write-Host "$sayac Gemini seridi baslatildi. Bittiginde Claude'a 'Gemini seritleri bitti' yaz." }
