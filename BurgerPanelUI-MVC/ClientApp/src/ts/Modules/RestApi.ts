export async function PostRequestWithBody(url:string,body:any) {
    let post = await fetch(`${url}`, {
        method: "POST",
        headers: {
            'Content-Type': 'application/json', 
            'Accept': 'application/json'        
        },
        body: JSON.stringify(body),
    });
}
export async function PostRequest(url:string){
    let post = await fetch(`${url}`, {
        method: "POST",
    });
}

export async function PostRequestWithBodyAndReturnBody(url:string,body:any){
    let post = await fetch(`${url}`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body),
    });
    
    if(!post.ok){
       console.log(post.statusText);
        console.log(""+post.status);

    }
    return await post.json();
}

export async function PostRequestIfErrorReturn(url:string):Promise<any>{
    let post = await fetch(`${url}`,{
        method: "POST",
    });
    if (!post.ok) {
        return await post.json();
    }
    return null;
}


export async function GetRequest(url:string){
    let response = await fetch(`${url}`);
    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }
    return await response.json();
}

export async function DeleteRequest(url:string){
    const response = await fetch(`${url}`, {
        method: "DELETE",
        headers: {
            "Content-Type": "application/json",
        },
    });
}
