function PolozkyProdeje({ polozky }) {
    const contents = polozky === undefined
        ? <tbody><tr><td colspan="2">Žádné položky.</td></tr></tbody>
        : polozky.map((polozka, index) => (
            <tbody>
                <tr key={index}>
                    <td colspan="2" className="tdModel">{polozka.vyrobceNazev} {polozka.modelNazev}</td>
                </tr>
                <tr>
                    <td>{polozka.bezDph}</td>
                    <td>{polozka.vcetneDph}</td>
                </tr>
            </tbody>
        ));

    return (
        <table>
            <thead>
                <tr>
                    <th>Název modelu</th>
                    <th></th>
                </tr>
                <tr>
                    <th className="thBottom">Cena bez DPH</th>
                    <th className="thBottom">Cena s DPH</th>
                </tr>
            </thead>
            {contents}
        </table>
    );
}

export default PolozkyProdeje;