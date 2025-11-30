import { CommonModule } from '@angular/common';
import { Component, Injector, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs/operators';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { AppComponentBase } from '@shared/app-component-base';
import { LocalizePipe } from '@shared/pipes/localize.pipe';
import { CourseDto, CreateUpdateFeedbackDto } from '@shared/models/course-feedback.models';
import { CourseFeedbackService } from '@shared/services/course-feedback.service';

@Component({
    selector: 'app-feedback-dialog',
    templateUrl: './feedback-dialog.component.html',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule, LocalizePipe],
})
export class FeedbackDialogComponent extends AppComponentBase implements OnInit {
    form: FormGroup;
    saving = false;
    uploading = false;
    courses: CourseDto[] = [];
    feedback?: CreateUpdateFeedbackDto;

    constructor(
        injector: Injector,
        private fb: FormBuilder,
        private service: CourseFeedbackService,
        private ref: DynamicDialogRef,
        public config: DynamicDialogConfig
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.courses = this.config.data?.courses ?? [];
        this.feedback = this.config.data?.feedback;

        this.form = this.fb.group({
            courseId: [this.feedback?.courseId ?? null, Validators.required],
            studentName: [this.feedback?.studentName ?? '', [Validators.required, Validators.maxLength(128)]],
            comment: [this.feedback?.comment ?? '', [Validators.required, Validators.maxLength(1024)]],
            rating: [this.feedback?.rating ?? 5, [Validators.required, Validators.min(1), Validators.max(5)]],
            proofFileName: [this.feedback?.proofFileName ?? null],
            proofFilePath: [this.feedback?.proofFilePath ?? null],
        });
    }

    save(): void {
        if (this.form.invalid) {
            this.form.markAllAsTouched();
            return;
        }

        this.saving = true;
        const payload: CreateUpdateFeedbackDto = {
            id: this.feedback?.id,
            ...this.form.value,
        };

        const request$ = this.feedback ? this.service.updateFeedback(payload) : this.service.createFeedback(payload);

        request$
            .pipe(
                finalize(() => {
                    this.saving = false;
                })
            )
            .subscribe({
                next: () => {
                    this.notify.success(this.l('SavedSuccessfully'));
                    this.close(true);
                },
                error: (error) => {
                    this.handleError(error);
                },
            });
    }

    uploadFile(event: Event): void {
        const input = event.target as HTMLInputElement;
        const file = input.files?.[0];
        if (!file) {
            return;
        }

        this.uploading = true;
        this.service
            .uploadProof(file)
            .pipe(
                finalize(() => {
                    this.uploading = false;
                    if (input) {
                        input.value = '';
                    }
                })
            )
            .subscribe({
                next: (result) => {
                    this.form.patchValue({
                        proofFileName: result.fileName,
                        proofFilePath: result.filePath,
                    });
                    abp.notify.success(this.l('SavedSuccessfully'));
                },
                error: (error) => {
                    this.handleError(error);
                },
            });
    }

    removeFile(): void {
        this.form.patchValue({ proofFileName: null, proofFilePath: null });
    }

    close(result?: boolean): void {
        this.ref.close(result);
    }

    private handleError(error: any): void {
        const message = error?.error?.error?.message ?? this.l('AnErrorOccurred');
        abp.message.error(message);
    }
}
