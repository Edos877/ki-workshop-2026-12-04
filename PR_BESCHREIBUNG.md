# Treuebonus für langjährige Kunden

## Was wurde geändert und warum

Der Vertrieb möchte Kunden belohnen, die schon lange bei uns bestellen.

- Neue Klasse `LoyaltyBonusCalculator`: ab 2 vollen Jahren als Kunde gibt es
  2 %, ab 5 vollen Jahren 4 % auf den Warenwert nach Rabatt, höchstens 25 € je
  Bestellung.
- Der Treuebonus mindert den Warenwert vor Versand und Steuer.
- Der Treuebonus ist nicht mit dem Gutschein SOMMER15 kombinierbar.
- `Customer` kennt jetzt das Datum der ersten Bestellung (`CustomerSince`),
  `OrderResult` weist den Bonus aus (`LoyaltyBonus`).
- Die Bestätigungsmail nennt den Treuebonus in einer eigenen Zeile.

## Risiken und betroffene Bereiche

- Gering. Kunden ohne `CustomerSince` bekommen keinen Bonus, für sie ändert
  sich nichts.
- Öffentliche Schnittstellen bleiben unverändert.
- Keine neuen Pakete, keine Zugangsdaten, keine sensiblen Daten.

## Wie wurde getestet

- 5 neue Tests in `LoyaltyBonusTests`, alle Grenzfälle sind abgedeckt, auch
  die Obergrenze von 25 €.
- Die 18 bestehenden Tests laufen unverändert weiter.
- `dotnet test`: 23 von 23 grün.
