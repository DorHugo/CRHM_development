const SignUpForm = document.getElementById("SignUpForm") as HTMLFormElement;
const codeInput = document.getElementById("codeId") as HTMLInputElement;

interface LogInDto {
    gemeente?: string;
    geslacht?: string;
    email?: string;
    firstName?: string;
    lastName?: string;
}

SignUpForm.addEventListener("submit", async (e)=> {
    e.preventDefault();

    const response = await fetch(`/api/Accounts/LoginWithCode/${encodeURIComponent(codeInput.value)}`, {
        method: "POST",
    });

    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`Fout bij het toevoegen van QuestionGroup: ${response.status} - ${errorText}`);
    }
    const result = await response.json();

    if (result.redirectUrl) {
        window.location.href = result.redirectUrl;
    } else {
        console.error('No redirect URL provided');
    }
})


