import { useEffect, useState } from 'react';
import InformacniZprava from '../components/InformacniZprava';
import PolozkyProdeje from '../components/PolozkyProdeje';

function ImportProdejnichDatPage() {
    const [zprava, setZprava] = useState("Vyberte XML soubor prodejů.");
    const [statistikaModelu, setStatistikaModelu] = useState();

    useEffect(() => {
        nactiVikendoveProdeje();
    }, []);

    return (
        <div>
            <h1>Import prodejních dat z XML</h1>
            <InformacniZprava zprava={zprava} />
            <PolozkyProdeje polozky={statistikaModelu} />
            <br />
        </div>
    );

    async function nactiVikendoveProdeje() {
        // Bylo nutné nastavit proxy v souboru "...\TeswReactApp\teswreactapp.client\vite.config.js".
        try {
            const response = await fetch('api/importprodeju');
            if (response.ok) {
                const data = await response.json();
                setStatistikaModelu(data);
                setZprava(`Statistiky zobrazeny. Počet modelů: ${data.length}`);
            } else {
                setZprava(`Chyba při načítání statistik: ${response.status} ${response.statusText}`);
            }
        } catch (error) {
            console.error('Chyba při načítání statistik: ', error);
        }
    }
}

export default ImportProdejnichDatPage;