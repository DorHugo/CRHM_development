import '../../scss/ResultPage.scss'

document.getElementById('btnFinishRec')?.addEventListener('click', async function () {
    const button = this as HTMLButtonElement;
    const recId = button.dataset.recId;
    const tenant = button.dataset.tenant;
    const originalHtml = button.innerHTML;


    if (!recId) {
        alert('Recommendation ID is missing');
        return;
    }

    if (!confirm('Are you sure you want to end voting for this recommendation? This action cannot be undone.')) {
        return;
    }

    try {
        button.disabled = true;
        button.innerHTML = '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Processing...';

        const response = await fetch(`/api/PanelManagement/Endvoting/${recId}`, {
            method: 'GET',
            headers: {
                'X-Tenant': tenant || '',
                'Content-Type': 'application/json'
            }
        });

        if (response.redirected) {
            window.location.href = response.url;
            return;
        }

        if (!response.ok) {
            const error = await response.text();
            throw new Error(error || 'Failed to end voting');
        }

        const result = await response.json();
        if (result.panelId) {
            window.location.href = `/PanelManagement/GetAllResults?panelId=${result.panelId}`;
        }
    } catch (error) {
        console.error('Error ending voting:', error);
        alert(`Error: ${error instanceof Error ? error.message : 'Unknown error'}`);
    } finally {
        button.disabled = false;
        button.innerHTML = originalHtml;
    }
});