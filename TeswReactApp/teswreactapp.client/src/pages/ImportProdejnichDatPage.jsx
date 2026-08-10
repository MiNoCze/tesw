import { useEffect, useState } from 'react';
import InformacniZprava from '../components/InformacniZprava';
import XmlImporter from '../components/XmlImporter';
import PolozkyProdeje from '../components/PolozkyProdeje';
    
function ImportProdejnichDatPage() {
    const [zprava, setZprava] = useState("Vyberte XML soubor prodejů.");
    const [statistikaModelu, setStatistikaModelu] = useState();

    const handleImported = (zprava) => {
        setZprava(zprava);
        nactiVikendoveProdeje(false);
    };

    // Spuštění jen při startu (mount): Pole závislostí je prázdné []. Kód se provede přesně jednou po prvním zobrazení komponenty na stránce.
    useEffect(() => {
        nactiVikendoveProdeje(true);
    }, []);

    return (
        <div>
            <h1>Import prodejních dat z XML</h1>
            <InformacniZprava zprava={zprava} />
            <br />
            <XmlImporter onImported={handleImported} />
            <br />
            <PolozkyProdeje polozky={statistikaModelu} />
            <br />
        </div>
    );

    async function nactiVikendoveProdeje(nastavZpravu) {
        try {
            // Bylo nutné nastavit proxy v souboru "...\TeswReactApp\teswreactapp.client\vite.config.js".
            const response = await fetch("api/importprodeju");
            if (!response.ok) {
                throw new Error(`Chyba při načítání statistik: ${response.status}. Stiskněte klávesu F5.`);
            }
            const data = await response.json();
            setStatistikaModelu(data);
            if (nastavZpravu) {
                setZprava(`Statistiky zobrazeny. Počet modelů: ${data.length}`);
            }
        } catch (error) {
            setZprava(error.message);
        }
    }
}

export default ImportProdejnichDatPage;