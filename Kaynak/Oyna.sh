#!/usr/bin/env bash
# Oyunu Play'de bir kez açar, açıkken istenen kadar deneme çalıştırır, sonunda kapatır. Açılış ve kapanış uzun sürdüğü için denemeler tek açılışta toplanır.
# Unity projesinin parçası değildir; ana ajan Git Bash'te çalıştırır. Kullanımı `neon-kontrol` tarifi bölüm 3'te.
#
#   bash Kaynak/Oyna.sh ac [acilis]                          Play'e girer, boş deneme yuvasını (5; menüde görünmez) başlatır; açılış ve görev yalnızca 'acilis' yazılırsa oynar
#   bash Kaynak/Oyna.sh dene <dosya.cs> <Sinif.Metot> [sn] [args]  denemeyi çalıştırır; oyun açık kalır (varsayılan süre sınırı 60 sn)
#   bash Kaynak/Oyna.sh kapat                                Play'den çıkar, deneme yuvasını temizler

cd "$(dirname "$0")/.." || exit 1
P="--project-path UnityProject"
kayitlar="$(cygpath "$USERPROFILE")/AppData/LocalLow/StorkWorks/Storky"
yuva="$kayitlar/Kayit_Editor5.json"
isaret="$(cygpath "$LOCALAPPDATA")/Temp/StorkyOynaAcik"     # deneme yuvasını bu betiğin açtığını gösterir

# Yardımcılar
sor() { unity command script eval "return $1;" $P 2>/dev/null | tr -d ' \n' | grep -qi '"result":"\?true'; }
bekle() { local son=$((SECONDS + $2)); until sor "$1"; do [ $SECONDS -ge $son ] && return 1; sleep 0.5; done; }
hatalar() { echo "Konsol: $(unity command console get --level error $P 2>/dev/null | tr -d ' \n' | grep -o '"counts":{[^}]*}')"; }

# Komutlar
ac() {
    sor "true" || { echo "HATA: Unity açık değil ya da derleniyor."; exit 1; }
    sor "UnityEditor.EditorApplication.isPlaying" && { echo "HATA: oyun zaten açık. Safa oynuyor olabilir; bu betik açtıysa önce 'kapat'."; exit 1; }
    [ -e "$yuva" ] && [ ! -e "$isaret" ] && { echo "HATA: deneme yuvası dolu; önceki denemeden kalmış olabilir, önce içine bak."; exit 1; }
    touch "$isaret"; rm -f "$yuva" "$yuva.yedek"
    unity command console clear $P >/dev/null 2>&1
    unity command editor.playmode start $P >/dev/null 2>&1
    # Menüde timeScale 0'dır, oyun zamanı ilerlemez; hazır olduğu kare sayısından anlaşılır
    bekle "UnityEditor.EditorApplication.isPlaying && UnityEngine.Time.frameCount > 30 && UnityEngine.Object.FindAnyObjectByType<LeylekHareket>() != null" 45 || { echo "HATA: oyun açılmadı."; hatalar; exit 1; }
    local kapali=true; [ "$1" = acilis ] && kapali=false
    unity command script eval "GorevYonetici.AcilisKapali = $kapali; UnityEngine.Object.FindAnyObjectByType<AnaMenu>().YuvaBaslat(4); return true;" $P >/dev/null 2>&1
    bekle "!AnaMenu.Acik" 30 || { echo "HATA: menü kapanmadı."; hatalar; exit 1; }
    echo "Oyun açık (${SECONDS} sn)."; hatalar
}

dene() {
    [ -f "$1" ] && [ -n "$2" ] || { echo "Kullanım: dene <dosya.cs> <Sinif.Metot> [sn]"; exit 1; }
    sor "UnityEditor.EditorApplication.isPlaying" || { echo "HATA: oyun kapalı, önce 'ac'."; exit 1; }
    unity command script run --file "$(cygpath -am "$1")" --entry "$2" --timeout "${3:-60}" ${4:+--args "$4"} $P 2>&1 | sed 's/\\r//g; s/\\n/\n/g; s/\\u002B/+/g' | cut -c1-2000 | head -80
    echo "Süre: ${SECONDS} sn"; hatalar
}

kapat() {
    [ -e "$isaret" ] || { echo "HATA: oyunu bu betik açmadı; dokunulmadı."; exit 1; }
    unity command editor.playmode stop $P >/dev/null 2>&1
    bekle "!UnityEditor.EditorApplication.isPlaying && !UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode" 60 || { echo "HATA: oyun kapanmadı."; exit 1; }
    rm -f "$yuva" "$yuva.yedek" "$isaret"
    echo "Oyun kapandı (${SECONDS} sn)."
}

case "$1" in
    ac) ac "$2" ;;
    dene) dene "$2" "$3" "$4" "$5" ;;
    kapat) kapat ;;
    *) sed -n '2,7p' "$0" ;;
esac
