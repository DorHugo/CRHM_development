const SignUpForm = document.getElementById("SignUpForm") as HTMLFormElement;
const codeInput = document.getElementById("codeId") as HTMLInputElement;

interface LogInDto {
    gemeente?: string;
    geslacht?: string;
    recruitmentId?: string;
    code: string;
}

SignUpForm.addEventListener("submit", async (e) => {
    e.preventDefault();

    const response = await fetch(`/api/Accounts/LoginWithCode/${encodeURIComponent(codeInput.value)}`, {
        method: "POST",
    });

    if (response.status == 403 || response.redirected) {
        window.alert('This code was already used, please enter a code that has not been used.')
    } else {
        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Fout bij het toevoegen van QuestionGroup: ${response.status} - ${errorText}`);
        }
    }
    const result = await response.json();

    if (result.redirectUrl) {
        window.location.href = result.redirectUrl;
    } else {
        console.error('No redirect URL provided');
    }
})


