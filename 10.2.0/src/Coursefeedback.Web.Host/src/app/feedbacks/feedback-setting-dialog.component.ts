import { CommonModule } from '@angular/common';
import { Component, Injector, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs/operators';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { AppComponentBase } from '@shared/app-component-base';
import { LocalizePipe } from '@shared/pipes/localize.pipe';
import { FeedbackSettingDto } from '@shared/models/course-feedback.models';
import { CourseFeedbackService } from '@shared/services/course-feedback.service';

@Component({
    selector: 'app-feedback-setting-dialog',
    templateUrl: './feedback-setting-dialog.component.html',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule, LocalizePipe],
})
export class FeedbackSettingDialogComponent extends AppComponentBase implements OnInit {
    form: FormGroup;
    saving = false;
    currentSetting: FeedbackSettingDto;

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
        this.currentSetting = this.config.data?.setting ?? { maxFeedbackPerCourse: 100 };
        this.form = this.fb.group({
            maxFeedbackPerCourse: [
                this.currentSetting.maxFeedbackPerCourse,
                [Validators.required, Validators.min(1), Validators.max(1000)],
            ],
        });
    }

    save(): void {
        if (this.form.invalid) {
            this.form.markAllAsTouched();
            return;
        }

        this.saving = true;
        const payload: FeedbackSettingDto = this.form.value;

        this.service
            .updateFeedbackSetting(payload)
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
                    const message = error?.error?.error?.message ?? this.l('AnErrorOccurred');
                    abp.message.error(message);
                },
            });
    }

    close(result?: boolean): void {
        this.ref.close(result);
    }
}
