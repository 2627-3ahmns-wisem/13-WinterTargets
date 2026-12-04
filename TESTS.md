# Tests

## 1. Spielstart
Projekt über den Unity Hub öffnen, `ShootingScene` öffnen, Play drücken.
Erwartet: Keine Fehler in der Console, Ziele erscheinen jede Sekunde, Punkte 0, Zeit 60.
Ergebnis: Passt. Keine Fehler, Kugeln erscheinen, Punkte 0, Zeit 60.

## 2. Punktewerte
Rote, goldene und blaue Kugel treffen.
Erwartet: Rot +10, Gold +20, Blau −10. Jede Kugel zählt nur einmal.
Ergebnis: Passt. Rot +10, Gold +20 (von -10 auf 10), Blau −10. Zwei übereinanderliegende rote Kugeln mit Doppelklick: jede zählte genau einmal (+20 insgesamt).

## 3. Negativer Punktestand
Am Anfang nur eine blaue Kugel treffen.
Erwartet: Anzeige zeigt -10.
Ergebnis: Passt. Punkte gingen 10 → 0 → -10, Anzeige zeigt -10.

## 4. Spawn-Verteilung
Eine Runde ohne Klicken laufen lassen und Kugeln zählen.
Erwartet: Ungefähr 60 % rot, 30 % blau, 10 % Gold.
Ergebnis: Nach Längerem Spielen merkt man das Rote Kugeln am häufigsten kommen, seltener Blaue und am seltensten Goldene-

## 5. Bewegung
Eine Kugel am Rand beobachten und anklicken.
Erwartet: Sie dreht am Rand um, bleibt im Spielfeld und ist anklickbar.
Ergebnis: Funktoniert genau wie Erwartet

## 6. Countdown und Ende (Grenzfall)
Time Left auf 10 stellen und in der letzten Sekunde eine Kugel treffen.
Erwartet: Treffer zählt noch, bei 0 verschwinden alle Kugeln und es kommen keine neuen.
Ergebnis: Passt. Bei "Zeit: 1" rote Kugel getroffen, Score ging von 10 auf 20. Danach "ZEIT UM!", "Dein Score ist: 20", alle Kugeln weg, keine neuen.

## 7. Neustart
Nach dem Ende R drücken.
Erwartet: Zeit wieder 60, Punkte wieder 0.
Ergebnis: Passt. Nach R: Zeit 60, Punkte 0, neue Kugeln kommen.

## 8. Schwierigkeit am Anfang
Play drücken, beim GameManager im Inspector auf Current Speed schauen.
Erwartet: Current Speed ist 150, die Kugeln sind langsam.
Ergebnis:

## 9. Schwierigkeit am Ende (Obergrenze)
Im Play Mode Time Left auf 10 stellen.
Erwartet: Current Speed ist 350 und steigt nicht weiter, neue Kugeln sind deutlich schneller.
Ergebnis:

## 10. Erster Highscore
In Unity Edit > Clear All PlayerPrefs, dann eine Runde spielen.
Erwartet: Am Ende steht "NEUER HIGHSCORE!".
Ergebnis:

## 11. Schlechtere Runde
Danach eine Runde mit weniger Punkten spielen.
Erwartet: Am Ende steht "Highscore: (alter Wert)", der Highscore bleibt gleich.
Ergebnis:

## 12. Highscore nach Neustart
Play Mode beenden (oder Unity schließen), wieder starten und eine schlechte Runde spielen.
Erwartet: Der alte Highscore wird immer noch angezeigt.
Ergebnis:

## Gefundener Fehler
In der letzten Sekunde stand schon "Zeit: 0", obwohl man noch Punkte bekommen hat.
Grund: `(int)timeLeft` schneidet ab, aus 0,7 wird 0.
Fix: `Mathf.CeilToInt(timeLeft)` rundet auf, aus 0,7 wird 1.
Geprüft mit Test 6: Jetzt steht in der letzten Sekunde 1 und erst am Ende 0.
