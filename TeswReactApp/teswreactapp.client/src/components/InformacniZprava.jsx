function InformacniZprava({ zprava }) {
    const date = new Date();
    let prefix = date.toLocaleTimeString() + " ";
    const contents = zprava === undefined || zprava.length === 0
        ? prefix
        : prefix + zprava;
        
    return (
        <p className="informacni-zprava">{contents}</p>
    );
}

export default InformacniZprava;