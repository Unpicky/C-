
# 🪓 Schere-Stein-Papier (Rock-Paper-Scissors)

Ein einfaches Konsolenspiel in **C#**, bei dem du gegen den Computer spielst.

## 🎮 Features

- Spieler wählt: **Schere**, **Stein** oder **Papier**
- Computer wählt zufällig
- Das Programm ermittelt den Gewinner nach klassischen Regeln
- Punktezählung über mehrere Runden (Best of X)
- Der Spieler kann die Anzahl der Runden selbst bestimmen (z. B. 3, 5, 7, 9 …)
- Statistik am Ende (Siege, Niederlagen, Unentschieden)

## 🧠 Regeln

| Spieler | Computer | Ergebnis |
|----------|-----------|-----------|
| Schere | Papier | Spieler gewinnt |
| Stein | Schere | Spieler gewinnt |
| Papier | Stein | Spieler gewinnt |
| Gleich | Gleich | Unentschieden |

## ⚙️ Installation und Ausführung

### Voraussetzungen

- [.NET SDK](https://dotnet.microsoft.com/download) (Version 6.0 oder neuer)

### Schritte

1. Lade die Datei **SchereSteinPapier.cs** herunter  
2. Öffne ein Terminal im Projektordner  
3. Kompiliere das Programm:

   ```bash
   csc SchereSteinPapier.cs
   ```

4. Starte das Spiel:

   ```bash
   SchereSteinPapier.exe
   ```

## 🏁 Beispiel

```
Willkommen zu Schere-Stein-Papier!
Wähle Anzahl der Runden (Best of X, muss ungerade sein): 5

Runde 1 von 5
Wähle: 1 = Schere, 2 = Stein, 3 = Papier
2
Du wählst: Stein
Computer wählt: Schere
Du gewinnst diese Runde!

--- Spielstatistik ---
Deine Siege: 3
Computer-Siege: 2
Unentschieden: 0
🎉 Du bist der Gewinner!
```

## ✨ Autor

Erstellt von **ChatGPT (GPT‑5)** – Beispielprojekt für Konsolenprogrammierung in C#.
