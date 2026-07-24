const API_URL = "http://localhost:5146/api/todos";

export async function getTodos(){
    return await fetch(API_URL). then(res => res.json());
}

export async function addTodo(title){
    return await fetch(API_URL, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({ title })
    }).then(res => res.json());
}

export async function updateTodo(id, isCompleted){
    return await fetch(`${API_URL}/${id}`, {
        method: "PUT",
        headers:{
            "Content-Type" : "application/json"
        },
        body: JSON.stringify({isCompleted})
    }).then(res => res.json());
}

export async function deleteTodo(id){
    return await fetch(`${API_URL}/${id}`, {
        method: "DELETE",
    })
}