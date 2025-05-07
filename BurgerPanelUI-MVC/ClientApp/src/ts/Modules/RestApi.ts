export async function PostRequestWithBody(url:string,body:any) {
    let post = await fetch(`${url}`, {
        method: "POST",
        body: JSON.stringify(body),
    });
}
export async function PostRequest(url:string){
    let post = await fetch(`${url}`, {
        method: "POST",
    });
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
