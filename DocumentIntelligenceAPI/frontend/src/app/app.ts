import { Component, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { interval, timer, of } from 'rxjs';
import { switchMap, takeWhile, catchError, finalize } from 'rxjs/operators';

interface ExtractionResult {
  name: string;
  policy_number: string;
  date: string;
  confidence: number;
  isValid: boolean;
  validationErrors: string[];
}

interface JobStatus {
  jobId: string;
  status: string;
  errorMessage?: string;
  result?: ExtractionResult;
  fileName?: string;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="app-container">
      <header class="header animate-in">
        <div class="logo-container">
          <div class="gemini-badge">Gemini Advanced</div>
          <h1>Production <span>AI Pipeline</span></h1>
        </div>
        <p class="subtitle">Google Gemini Document AI - Structured Data Extraction Lab</p>
      </header>

      <main class="main-content">
        <!-- Dashboard Stats (Phase 7: Final Integration) -->
        <div class="stats-row animate-in">
          <div class="stat-card glass">
            <span class="stat-value">{{ activeJobsCount() }}</span>
            <span class="stat-label">Active Jobs</span>
          </div>
          <div class="stat-card glass">
            <span class="stat-value">{{ completedJobsCount() }}</span>
            <span class="stat-label">Processed</span>
          </div>
        </div>

        <!-- Phase 2: File Upload (PDF / Image) -->
        <div class="upload-section animate-in" [class.hovering]="isDragging()" 
             (dragover)="onDragOver($event)" (dragleave)="onDragLeave()" (drop)="onDrop($event)">
          <div class="drop-zone glass">
            <div class="upload-icon-container">
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
                <path d="M7 16V4M7 4L3 8M7 4L11 8M13 4H21M13 9H21M13 14H21M13 19H21" stroke-linecap="round" stroke-linejoin="round"/>
              </svg>
            </div>
            <h3 class="file-name">{{ selectedFiles().length > 0 ? selectedFiles().length + ' Files selected' : 'Drop Documents' }}</h3>
            <p class="file-info">Accepts PDFs (Lab Ph 2: .pdf restriction)</p>
            <input type="file" (change)="onFileSelected($event)" accept="application/pdf" #fileInput multiple hidden>
            
            <div class="action-buttons">
              <button class="btn btn-primary" (click)="fileInput.click()">Select PDF</button>
              <button *ngIf="selectedFiles().length > 0" class="btn btn-success" (click)="startAdvancedProcessing()">Start Production Pipeline</button>
            </div>
          </div>
        </div>

        <!-- Phase 5: Async Processing & Phase 7: Combined Output -->
        <div class="pipeline-section" *ngIf="jobs().length > 0">
          <h2 class="section-title">Current Pipeline Jobs</h2>
          <div class="job-list">
            <div class="job-card glass animate-in" *ngFor="let job of jobs()">
              <div class="job-header">
                <div>
                  <span class="job-path">{{ job.fileName }}</span>
                  <div class="job-id">ID: {{ job.jobId }}</div>
                </div>
                <div class="status-badge" [class]="job.status.toLowerCase()">{{ job.status }}</div>
              </div>

              <!-- Phase 5: Processing Animation -->
              <div class="job-progress" *ngIf="job.status === 'Processing' || job.status === 'Pending'">
                <div class="progress-bar shimmer"></div>
              </div>

              <!-- Phase 3, 4 & 7: Final Output (Structured JSON) -->
              <div class="job-result" *ngIf="job.status === 'Completed' && job.result">
                <div class="result-header">
                  <span class="icon">✨</span>
                  <h4>Extraction Successful</h4>
                  <div class="confidence-badge" [class.high]="job.result.confidence > 0.8">
                    {{ (job.result.confidence * 100).toFixed(0) }}% Confidence
                  </div>
                </div>

                <div class="structured-output">
                  <div class="output-item">
                    <label>Name</label>
                    <div class="value">{{ job.result.name }}</div>
                  </div>
                  <div class="output-item">
                    <label>Policy Number</label>
                    <div class="value">{{ job.result.policy_number }}</div>
                  </div>
                  <div class="output-item">
                    <label>Date</label>
                    <div class="value">{{ job.result.date }}</div>
                  </div>
                </div>

                <!-- Phase 4: Validation Layer Display -->
                <div class="validation-info" *ngIf="job.result.validationErrors.length > 0">
                  <p class="error-header">Validation Warnings:</p>
                  <ul>
                    <li *ngFor="let err of job.result.validationErrors">{{ err }}</li>
                  </ul>
                </div>
              </div>

              <div class="job-error" *ngIf="job.status === 'Failed'">
                Error: {{ job.errorMessage }}
              </div>
            </div>
          </div>
        </div>

      </main>
    </div>
  `,
  styles: [`
    :host {
      --primary: #0071e3;
      --bg: #0b0b0d;
      --card-bg: rgba(26, 26, 29, 0.7);
      --text: #ffffff;
      --text-muted: #a1a1a6;
      --border: rgba(255, 255, 255, 0.1);
      --shadow: 0 8px 32px 0 rgba(0, 0, 0, 0.37);
      display: block;
      min-height: 100vh;
      background: radial-gradient(circle at top right, #1d1d1f, #050505);
      color: var(--text);
    }

    .app-container { max-width: 1000px; margin: 0 auto; padding: 60px 20px; font-family: -apple-system, sans-serif; }
    .header { text-align: center; margin-bottom: 50px; }
    .logo-container { display: flex; flex-direction: column; align-items: center; gap: 12px; margin-bottom: 16px; }
    .gemini-badge { background: linear-gradient(135deg, #1a73e8, #6d1b7b); padding: 4px 12px; border-radius: 20px; font-size: 11px; font-weight: 700; letter-spacing: 0.1em; text-transform: uppercase; }
    h1 { font-size: 48px; font-weight: 700; margin: 0; }
    h1 span { font-weight: 300; color: #404040; background: linear-gradient(to right, #6d1b7b, #1a73e8); -webkit-background-clip: text; -webkit-text-fill-color: transparent; }
    .subtitle { font-size: 19px; color: var(--text-muted); margin-top: 10px; }

    .stats-row { display: grid; grid-template-columns: 1fr 1fr; gap: 20px; margin-bottom: 30px; }
    .stat-card { padding: 24px; text-align: center; border-radius: 18px; }
    .stat-value { font-size: 32px; font-weight: 700; display: block; color: var(--primary); }
    .stat-label { font-size: 14px; color: var(--text-muted); text-transform: uppercase; letter-spacing: 0.05em; }

    .glass { background: var(--card-bg); backdrop-filter: blur(16px); border: 1px solid var(--border); box-shadow: var(--shadow); }

    .upload-section { transition: transform 0.3s ease; }
    .drop-zone { padding: 40px; text-align: center; border-radius: 24px; border: 2px dashed rgba(255, 255, 255, 0.05); }
    .upload-icon-container { width: 64px; height: 64px; background: rgba(0, 113, 227, 0.1); border-radius: 50%; display: flex; align-items: center; justify-content: center; color: var(--primary); margin: 0 auto 20px; }
    .btn { padding: 12px 28px; border-radius: 22px; font-size: 15px; font-weight: 500; cursor: pointer; border: none; transition: 0.2s; }
    .btn-primary { background: var(--primary); color: white; }
    .btn-success { background: linear-gradient(135deg, #34c759, #30b651); color: white; margin-left: 10px; }

    .pipeline-section { margin-top: 60px; }
    .section-title { font-size: 24px; font-weight: 600; margin-bottom: 24px; }
    .job-list { display: flex; flex-direction: column; gap: 20px; }
    .job-card { padding: 24px; border-radius: 20px; }
    .job-header { display: flex; justify-content: space-between; align-items: start; margin-bottom: 20px; }
    .job-path { font-weight: 600; font-size: 18px; }
    .job-id { font-size: 12px; color: var(--text-muted); font-family: monospace; }
    .status-badge { padding: 6px 14px; border-radius: 12px; font-size: 12px; font-weight: 600; text-transform: uppercase; }
    .status-badge.completed { background: rgba(52, 199, 89, 0.1); color: #34c759; }
    .status-badge.processing { background: rgba(0, 113, 227, 0.1); color: var(--primary); }
    .status-badge.failed { background: rgba(255, 59, 48, 0.1); color: #ff3b30; }

    .job-progress { height: 4px; background: rgba(255,255,255,0.05); border-radius: 2px; overflow: hidden; }
    .progress-bar.shimmer { width: 100%; height: 100%; background: linear-gradient(90deg, transparent, var(--primary), transparent); animation: shimmer 1.5s infinite; }

    .job-result { background: rgba(0,0,0,0.2); border-radius: 16px; padding: 20px; margin-top: 20px; }
    .result-header { display: flex; align-items: center; gap: 10px; margin-bottom: 20px; }
    .confidence-badge { font-size: 12px; padding: 4px 8px; border-radius: 6px; background: rgba(255,255,255,0.05); }
    .confidence-badge.high { color: #34c759; }

    .structured-output { display: grid; grid-template-columns: repeat(3, 1fr); gap: 15px; }
    .output-item label { font-size: 11px; text-transform: uppercase; color: var(--text-muted); display: block; margin-bottom: 4px; }
    .output-item .value { font-size: 15px; font-weight: 500; }

    .validation-info { margin-top: 15px; padding-top: 15px; border-top: 1px solid rgba(255,255,255,0.05); }
    .error-header { font-size: 12px; color: #ff9500; margin-bottom: 5px; }
    .validation-info ul { color: #ff9500; font-size: 12px; padding-left: 20px; }

    @keyframes shimmer { 0% { transform: translateX(-100%); } 100% { transform: translateX(100%); } }
    .animate-in { animation: fadeInUp 0.6s cubic-bezier(0.16, 1, 0.3, 1); }
    @keyframes fadeInUp { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: translateY(0); } }
  `]
})
export class App {
  selectedFiles = signal<File[]>([]);
  isDragging = signal(false);
  jobs = signal<JobStatus[]>([]);
  
  activeJobsCount = signal(0);
  completedJobsCount = signal(0);

  constructor(private http: HttpClient) {}

  onFileSelected(event: any) {
    this.selectedFiles.set(Array.from(event.target.files));
  }

  onDragOver(event: DragEvent) { event.preventDefault(); this.isDragging.set(true); }
  onDragLeave() { this.isDragging.set(false); }
  onDrop(event: DragEvent) {
    event.preventDefault();
    this.isDragging.set(false);
    if (event.dataTransfer?.files) {
      this.selectedFiles.set(Array.from(event.dataTransfer.files));
    }
  }

  startAdvancedProcessing() {
    this.selectedFiles().forEach(file => {
      this.uploadAndProcess(file);
    });
    this.selectedFiles.set([]);
  }

  private uploadAndProcess(file: File) {
    const formData = new FormData();
    formData.append('file', file);

    this.http.post<{ jobId: string }>('http://localhost:5000/api/document/upload', formData).subscribe({
      next: (response) => {
        const newJob: JobStatus = { jobId: response.jobId, status: 'Pending', fileName: file.name };
        this.jobs.update(js => [...js, newJob]);
        this.pollJobStatus(response.jobId);
        this.updateStats();
      },
      error: (err) => console.error("Upload failed", err)
    });
  }

  private pollJobStatus(jobId: string) {
    // Phase 5: GET /status/{jobId} polling
    timer(0, 2000).pipe(
      switchMap(() => this.http.get<JobStatus>(`http://localhost:5000/api/document/status/${jobId}`)),
      takeWhile(job => job.status !== 'Completed' && job.status !== 'Failed', true),
      catchError(err => of({ status: 'Failed', errorMessage: 'Connection lost' } as JobStatus)),
      finalize(() => this.updateStats())
    ).subscribe(update => {
      this.jobs.update(currentJobs => {
        return currentJobs.map(j => j.jobId === jobId ? { ...j, ...update } : j);
      });
    });
  }

  private updateStats() {
    const all = this.jobs();
    this.activeJobsCount.set(all.filter(j => j.status === 'Processing' || j.status === 'Pending').length);
    this.completedJobsCount.set(all.filter(j => j.status === 'Completed').length);
  }
}
