import React, { useMemo } from 'react';

function PolozkyProdeje({ polozky }) {
    const formatter = new Intl.NumberFormat(undefined, {
        useGrouping: true,
    });
    const contents = polozky === undefined || polozky.length === 0
        ?   <tr><td colSpan={2}>Žádné položky.</td></tr>
        :   polozky.map((polozka, index) => (
            <React.Fragment key={index}>
                <tr>
                    <td colSpan={2} className="tdLabel">{polozka.vyrobceNazev} {polozka.modelNazev}</td>
                </tr>
                <tr>
                    <td>{formatter.format(polozka.bezDph)}</td>
                    <td>{formatter.format(polozka.vcetneDph)}</td>
                </tr>
            </React.Fragment>
            ))

    return (
        <table>
            <thead>
                <tr>
                    <th>Název modelu</th>
                    <th></th>
                </tr>
                <tr>
                    <th className="thSplitter">Cena bez DPH</th>
                    <th className="thSplitter">Cena s DPH</th>
                </tr>
            </thead>
            <tbody>
                {contents}
            </tbody>
        </table>
    );
}

export default PolozkyProdeje;