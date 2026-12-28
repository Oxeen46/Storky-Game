#!/bin/bash
# Görevleri kendi oynayan bot. Önce: bash Kaynak/Oyna.sh ac
#   GorevBotu.sh ana "adım;hız;durulacak adım" [sn]   (örnek "20;2;30"; adım 0 = bulunduğu yerden)
#   GorevBotu.sh yan "kimlik;hız" [sn]                (yan görev 10+no, mini oyun 31+sıra)
#   GorevBotu.sh dur
# Günlük ve görüntüler: %TEMP%/StorkyBot (log.txt, pafta*.jpg)
cd "$(dirname "$0")/../.." || exit 1
B="$(cygpath -u "$(cygpath -w /tmp)")/StorkyBot"; mkdir -p "$B"
[ "$1" = dur ] && { touch "$B/dur"; exit; }
rm -f "$B/bitti.txt" "$B/dur"
m=Ana; [ "$1" = yan ] && m=Yan
rm -f "$B/log.txt"
C=$(bash Kaynak/Oyna.sh dene Kaynak/Gorev/GorevBotu.cs BotAc.$m 30 "[\"$2\"]" | grep -o '"result":"[^"]*"\|error[^"]*\|HATA.*\|"message":"[^"]*"' | head); echo "$C"
# Bot başlamadıysa boşuna bekleme
case "$C" in *'"result"'*) ;; *) echo "BOT BASLAMADI"; exit 1;; esac
t=0; while [ ! -f "$B/bitti.txt" ] && [ $t -lt ${3:-50} ]; do sleep 1; t=$((t+1)); done
touch "$B/dur"; tail -70 "$B/log.txt"
