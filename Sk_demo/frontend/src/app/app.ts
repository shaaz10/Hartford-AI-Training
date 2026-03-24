import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { marked } from 'marked';

interface ChatMessage {
  sender: 'user' | 'assistant';
  model: 'gemini' | 'grok';
  text: string;
  html?: string;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  messages = signal<ChatMessage[]>([]);
  userInput = signal('');
  isLoading = signal(false);
  selectedModel = signal<'gemini' | 'grok'>('gemini');
  
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5006/api';

  async sendMessage() {
    const text = this.userInput().trim();
    if (!text) return;

    const currentModel = this.selectedModel();
    this.messages.update(msgs => [...msgs, { sender: 'user', model: currentModel, text }]);
    this.userInput.set('');
    this.isLoading.set(true);

    const endpoint = currentModel === 'gemini' ? `${this.apiUrl}/chat` : `${this.apiUrl}/grok`;

    this.http.post<{response: string}>(endpoint, { message: text }).subscribe({
      next: async (res) => {
        const parsedHtml = await marked.parse(res.response);
        this.messages.update(msgs => [...msgs, { 
          sender: 'assistant', 
          model: currentModel, 
          text: res.response, 
          html: parsedHtml 
        }]);
        this.isLoading.set(false);
      },
      error: async (err) => {
        console.error('Error fetching from API', err);
        const errorHtml = await marked.parse('**Error**: Could not reach the chatbot service.');
        this.messages.update(msgs => [...msgs, { 
          sender: 'assistant', 
          model: currentModel, 
          text: 'Error', 
          html: errorHtml 
        }]);
        this.isLoading.set(false);
      }
    });
  }

  setModel(model: 'gemini' | 'grok') {
    this.selectedModel.set(model);
  }
}
