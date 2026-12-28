// JavaScript for InvitationLinkCard component
export function renderQrCode(canvasElement, text) {
    if (!window.QRCode) {
        throw new Error('QRCode-biblioteket er ikke indlæst.');
    }

    if (canvasElement) {
        return window.QRCode.toCanvas(canvasElement, text, { width: 200, margin: 1 });
    }
}

export function printSection() {
    window.print();
}