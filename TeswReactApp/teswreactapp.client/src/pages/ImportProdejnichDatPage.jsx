import { useEffect, useState } from 'react';
import PolozkyProdeje from '../components/PolozkyProdeje';

function ImportProdejnichDatPage() {
    const [statistikaModelu, setStatistikaModelu] = useState();

    useEffect(() => {
        nactiVikendoveProdeje();
    }, []);

    return (
        <div>
            <h1>Import prodejních dat z XML</h1>
            <PolozkyProdeje polozky={statistikaModelu} />
            <br />
        </div>
    );

    async function nactiVikendoveProdeje() {
        // Bylo nutné nastavit proxy v souboru "...\TeswReactApp\teswreactapp.client\vite.config.js".
        const response = await fetch('api/importprodeju');
        if (response.ok) {
            const data = await response.json();
            setStatistikaModelu(data);
        }
    }
}

export default ImportProdejnichDatPage;