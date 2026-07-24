<script setup>
defineProps({
    item: Object,
    onToggle: Function,
    onDelete: Function
})
</script>

<template>
    <div
        style="display: flex; align-items: center; gap: 10px; margin-bottom: 8px;">
        <input 
            type="checkbox"
            :checked="item.isComplete"
            @change="onToggle(item.id, !item.isComplete)"/>
        
            <span :style="item.isComplete ? 'text-decoration: line-through;' : ''">
                {{item.title}}
            </span>

            <button @click="onDelete(item.id)">
                Delete
            </button>
    </div>
</template>