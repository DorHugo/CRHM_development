import {Alert} from 'bootstrap';


export async function PostRequestWithBody(url: string, body: any, response: boolean) {
    let post = await fetch(`${url}`, {
        method: "POST",
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
        body: JSON.stringify(body),
    });
    if (!post.ok) {
        await showError("Oei er is een foutje verlopen bij het verzenden van deze gegevens, als dit nog gebeurt kan je via hier [LINK] een admin contacteren")
    }
    if (response) {
        return await post.json();
    }
}

export async function PostRequest(url: string) {
    let post = await fetch(`${url}`, {
        method: "POST",
    });
    if (!post.ok) {
        console.log("error status :" + post.statusText);
        console.log("Check if url wrong" + post.url);
        await showError("Oei er is een foutje verlopen bij het verzenden van deze gegevens, als dit nog gebeurt kan je via hier [LINK] een admin contacteren")
    }
}

export async function PostRequestIfErrorReturn(url: string): Promise<any> {
    let post = await fetch(`${url}`, {
        method: "POST",
    });
    if (!post.ok) {
        return await post.json();
    }
    return null;
}


export async function GetRequest(url: string) {
    let response = await fetch(`${url}`);
    if (!response.ok) {
        console.log("error status :" + response.status);
        console.log("Check if url wrong" + response.url);
        await showError("Het ziet er naar uit dat het inladen van sommige items niet is gelukt, als dit nog gebeurt kan je via hier [LINK] een admin contacteren")
    }

    const contentType = response.headers.get("content-type");
    if (contentType && contentType.includes("application/json")) {
        return await response.json();
    } else {
        return await response.text();
    }
}

export async function RawGetRequest(url: string): Promise<Response> {
    const response = await fetch(url);
    if (!response.ok) {
        console.error("error status:", response.status);
        console.error("Check if URL is wrong:", response.url);
        await showError("Het inladen van sommige items is mislukt. Contacteer een admin via [LINK] als dit aanhoudt.");
        throw new Error("Fetch failed");
    }
    return response; // <-- geeft Response object terug
}

export async function DeleteRequest(url: string) {
    const response = await fetch(`${url}`, {
        method: "DELETE",
        headers: {
            "Content-Type": "application/json",
        },
    });
    if (!response.ok) {
        console.log("error status :" + response.status);
        console.log("Check if url wrong" + response.url);
        await showError("Het zien er naar uit dat het verwijderen van niet is gelukt, als dit nog gebeurt kan je via hier [LINK] een admin contacteren")
    }
}

export async function UpdateRequest(url: string, body: any, response: boolean) {
    let Update
    if (body) {
        Update = await fetch(`${url}  `, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify(body)
        });
    } else {
        Update = await fetch(`${url}  `, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json",
            },
        });
    }
    if (!Update.ok) {
        await showError("Oei er is een foutje verlopen bij het updaten van deze gegevens, als dit nog gebeurt kan je via hier [LINK] een admin contacteren")
    }
    if (response) {
        return await Update.json();
    }
}

export async function showError(message: string): Promise<any> {
    const errordiv = document.getElementById("alert") as HTMLDivElement;

    errordiv.innerHTML += `<div class="alert alert-warning alert-dismissible fade show" role="alert">
             <strong>Probleem!</strong> ${message}
                 <button type="button" class="btn-close" id="closeAlertBtn"></button>
              </div>`
    document.getElementById('closeAlertBtn')?.addEventListener('click', () => {
        const alertNode = document.querySelector('.alert');
        if (alertNode) {
            const bsAlert = Alert.getOrCreateInstance(alertNode);
            bsAlert.close();
        }
    });
}

