# Praktické zadání pro uchazeče - programátory

## 1. Navrhněte datovou strukturu ve formátu XML a naplňte ji manuálně daty dle tabulky níže

Tabulka prodaných vozů:
~~~
Název modelu (string) Datum prodeje (datetime) Cena (double) DPH (double)
-------------------------------------------------------------------------
Škoda Oktávia 2.12.2010 500.000,- 20
Škoda Felicia 3.12.2000 210.000,- 20
Škoda Fabia 4.12.2010 350.000,- 20
Škoda Oktávia 4.12.2010 500.000,- 20
Škoda Oktávia 5.12.2010 500.000,- 20
Škoda Fabia 5.12.2010 350.000,- 20
Škoda Fabia 6.12.2010 350.000,- 20
Škoda Forman 4.12.2000 100.000,- 19
Škoda Favorit 5.12.2000 80.000,- 19
Škoda Forman 6.12.2000 100.000,- 19
Škoda Felicia 3.12.2000 210.000,- 19
Škoda Felicia 2.12.2000 210.000,- 19
Škoda Oktávia 7.12.2010 500.000,- 20
~~~

Řešení bylo realizováno za asistence agenta Microsoft Copilot.

Použité prompty:

> Ze souboru input.xml vytvoř XSD schéma a ulož ho jako soubor input.xsd

> Aktualizuj soubor input.xml vstupem, kde elementy "znacka model datum cena dph" mají hodnoty: Škoda Oktávia 2.12.2010 500.000,- 20 Škoda Felicia 3.12.2000 210.000,- 20 Škoda Fabia 4.12.2010 350.000,- 20 Škoda Oktávia 4.12.2010 500.000,- 20 Škoda Oktávia 5.12.2010 500.000,- 20 Škoda Fabia 5.12.2010 350.000,- 20 Škoda Fabia 6.12.2010 350.000,- 20 Škoda Forman 4.12.2000 100.000,- 19 Škoda Favorit 5.12.2000 80.000,- 19 Škoda Forman 6.12.2000 100.000,- 19 Škoda Felicia 3.12.2000 210.000,- 19 Škoda Felicia 2.12.2000 210.000,- 19 Škoda Oktávia 7.12.2010 500.000,- 20

Po vytvoření souboru **input.xml**, byl z důvodu vylepšení návrhu, element "model" přejmenován na "nazev" a element "vyrobce" na "model".

## 2. Ve vývojovém prostředí VisualStudio na platformě WPF (WinForms) v jazyku C# vytvořte program

Program bude mít následující funkcionalitu:

- Umožní uživateli vybrat XML soubor z disku.
- Načte vybraný XML soubor do tabulky.
- Pro každý model sečte celkovou cenu vozů prodaných o víkendu a vypočítá celkovou cenu s DPH.
- Výsledky zobrazí touto formou: 

~~~
Název modelu 
Cena bez DPH | Cena s DPH
-------------------------
Škoda XXXXX 
000,00 | 000,00 
Škoda YYYYY 
000,00 | 000,00 
Škoda ZZZZZ 
..... 
~~~

# Řešení je rozděleno do několika projektů

## CoreClassLibrary

Obsahuje entity, databázový kontext, migrační skripty a byznys logiku.

K vytvoření migračních skriptů, byly použity příkazy:

~~~
...\repos\tesw>dotnet ef migrations add InicialniMigrace --project CoreClassLibrary --startup-project TeswWpfApp
Done. To undo this action, use 'ef migrations remove'

...\repos\tesw>dotnet ef database update --project CoreClassLibrary --startup-project TeswWpfApp 
~~~

- https://learn.microsoft.com/cs-cz/ef/
- https://www.itnetwork.cz/csharp/efc
- https://learn.microsoft.com/cs-cz/ef/core/get-started/overview/first-app?tabs=netcore-cli
- https://learn.microsoft.com/cs-cz/ef/core/miscellaneous/connection-strings?tabs=dotnet-core-cli
- https://learn.microsoft.com/cs-cz/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0

## CoreTestProject

Jednotkové testy využívající xUnit a In-Memory databázi.

## TeswWpfApp

Uživatelské rozhraní pro výběr souboru a zobrazení stavu.

## UmlProject

Pro uml diagramy byl použit nástroj PlantUML, který má rozšíření pro VisualStudio.

Aby jej nebylo nutné instalovat, tak byly diagramy vygenerovány do PDF souborů.

# Instalace rozšíření pro VisualStudio

## PlantUML Editor

Vincent Dagpin

Nainstalováno do VisualStudio pomocí Správce rozšíření.

> Vyžaduje mít nainstalované Java JDK 8 nebo vyšší.

> Vyžaduje mít nainstalované Graphviz.

### Přepnutí renderování na „Local“ (Doporučeno)

Nejstabilnějším řešením je generovat diagramy přímo na počítači bez odesílání dat na internet: 

Nástroje > Možnosti > Jazyky > PlantUML > Advanced

Vyhledejte položku *Render Type* a změňte její hodnotu z Remote na Local. 

- https://plantuml.com/
- https://graphviz.org/download/
- https://marketplace.visualstudio.com/items?itemName=Vincent-Dagpin.PlantUMLEditor&ssr=false#overview
- https://medium.com/@elvis.gosselin/plantuml-for-database-modeling-1b71e6d4622d

# Autoři

V historii repository na GitHub se vyskytují dva autoři.

"MiNoCze" byl použit pro přihlášení na GitHub a vytvoření repozitory "tesw".

"mirno" byl již v minulosti vytvořen při instalaci nástroje Git na lokální počítač.

Řešení bylo realizováno za asistence Microsoft Copilot a Google Gemini.