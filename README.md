# Praktické zadání pro uchazeče - programátory

## Navrhněte datovou strukturu ve formátu XML a naplňte ji manuálně daty dle tabulky níže.

Řešení bylo realizováno za asistence agenta Microsoft Copilot.

Použité promty:

> Ze souboru input.xml vytvoř XSD schéma a ulož ho jako soubor input.xsd

> Aktualizuj soubor input.xml vstupem, kde elementy "znacka model datum cena dph" mají hodnoty: Škoda Oktávia 2.12.2010 500.000,- 20 Škoda Felicia 3.12.2000 210.000,- 20 Škoda Fabia 4.12.2010 350.000,- 20 Škoda Oktávia 4.12.2010 500.000,- 20 Škoda Oktávia 5.12.2010 500.000,- 20 Škoda Fabia 5.12.2010 350.000,- 20 Škoda Fabia 6.12.2010 350.000,- 20 Škoda Forman 4.12.2000 100.000,- 19 Škoda Favorit 5.12.2000 80.000,- 19 Škoda Forman 6.12.2000 100.000,- 19 Škoda Felicia 3.12.2000 210.000,- 19 Škoda Felicia 2.12.2000 210.000,- 19 Škoda Oktávia 7.12.2010 500.000,- 20

Po vytvoření souboru, byl z důvodu vylepšení návrhu, element "model" přejmenován na "nazev" a element "vyrobce" na "model".

# CoreClassLibrary

Obsahuje entity a databázový kontext.

> https://learn.microsoft.com/cs-cz/ef/

> https://www.itnetwork.cz/csharp/efc

# CoreTestProject

Jednotkové testy využívající xUnit a In-Memory databázi.

# TeswWpfApp

Uživatelské rozhraní pro výběr souboru a zobrazení stavu.

# UML

Pro uml diagramy byl použit nástroj PlantUML, který má rozšíření pro Visual Studio.

Aby jej nebylo nutné instalovat, tak byly diagramy vygenerovány do PDF souborů.

## PlantUML Editor

Vincent Dagpin

Nainstalováno do Visual Studio pomocí Správce rozšíření.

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
