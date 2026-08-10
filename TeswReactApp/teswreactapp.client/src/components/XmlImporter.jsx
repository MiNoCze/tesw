import { useState } from "react";

function XmlImporter({ onImported }) {
    const [fileSelected, setFileSelected] = useState(null);

    const saveFileSelected = (e) => {
        setFileSelected(e.target.files[0]);
    };

    const importFile = async (e) => {
        var zprava = "Vyberte soubor k importu.";
        if (fileSelected) {
            const formData = new FormData();
            formData.append("file", fileSelected);
            try {
                // Bylo nutné nastavit proxy v souboru "...\TeswReactApp\teswreactapp.client\vite.config.js".
                const response = await fetch("api/importprodeju/importujxml", {
                    method: "POST",
                    body: formData
                });
                if (!response.ok) {
                    throw new Error(`Chyba při importu souboru: ${response.status}.`);
                }
                const message = await response.json();
                zprava = message.text;
            } catch (error) {
                zprava = error.message;
            }
        }
        onImported(zprava);
    };

    return (
        <div className="souborovy-importer">
            <input type="button" value="Importovat" onClick={importFile} />
            <input id="fileInput" type="file" accept=".xml" onChange={saveFileSelected} />
        </div>
    );
};

export default XmlImporter;
