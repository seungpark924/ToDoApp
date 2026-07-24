<script setup>
import { ref, onMounted } from "vue";
import TodoItem from "./TodoItem.vue";
import { getTodos, addTodo, updateTodo, deleteTodo } from "../services/api.js"

const todos = ref([]);
const newTitle = ref("");

async function load(){
    todos.value = await getTodos();
}

async function add(){
    if(!newTitle.value.trim()) return;
    const newTodo = await addTodo(newTitle.value);
    todos.value.push(newTodo);
    newTitle.value = "";
}

async function toggle(id, isComplete){
    const updatedTodo = await updateTodo(id, isComplete);
    const ind = todos.value.findIndex(todo => todo.id == id);
    todos.value[ind] = updatedTodo;
}

async function remove(id){
    await deleteTodo(id);
    todos.value = todos.value.filter(todo => todo.id !== id);
}

onMounted(load);
</script>

<template>
    <div>
        <h2>Todo List</h2>
        <div style="margin-bottom: 16px;">
            <input v-model="newTitle" placeholder="Enter a new todo"/>
            <button @click="add">Add</button>
        </div>

        <TodoItem 
            v-for="item in todos"
            :key="item.id"
            :item="item"
            :onToggle="toggle"
            :onDelete="remove"
        />
    </div>
</template>