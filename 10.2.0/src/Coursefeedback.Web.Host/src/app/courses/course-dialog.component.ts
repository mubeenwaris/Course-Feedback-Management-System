import { CommonModule } from '@angular/common';
import { Component, Injector, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs/operators';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { AppComponentBase } from '@shared/app-component-base';
import { LocalizePipe } from '@shared/pipes/localize.pipe';
import { CourseDto, CreateUpdateCourseDto } from '@shared/models/course-feedback.models';
import { CourseFeedbackService } from '@shared/services/course-feedback.service';

@Component({
    selector: 'app-course-dialog',
    templateUrl: './course-dialog.component.html',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule, LocalizePipe],
})
export class CourseDialogComponent extends AppComponentBase implements OnInit {
    form: FormGroup;
    saving = false;
    course?: CourseDto;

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
        this.course = this.config.data?.course;
        this.form = this.fb.group({
            courseName: [this.course?.courseName ?? '', [Validators.required, Validators.maxLength(128)]],
            instructorName: [this.course?.instructorName ?? '', [Validators.required, Validators.maxLength(128)]],
            isActive: [this.course?.isActive ?? true],
        });
    }

    save(): void {
        if (this.form.invalid) {
            this.form.markAllAsTouched();
            return;
        }

        this.saving = true;
        const payload: CreateUpdateCourseDto = {
            id: this.course?.id,
            ...this.form.value,
        };

        const request$ = this.course ? this.service.updateCourse(payload) : this.service.createCourse(payload);

        request$
            .pipe(
                finalize(() => {
                    this.saving = false;
                })
            )
            .subscribe({
                next: () => {
                    this.notify.info(this.l('SavedSuccessfully'));
                    this.close(true);
                },
                error: (err) => {
                    this.handleError(err);
                },
            });
    }

    close(result?: boolean): void {
        this.ref.close(result);
    }

    private handleError(error: any): void {
        const message = error?.error?.error?.message ?? this.l('AnErrorOccurred');
        abp.message.error(message);
    }
}
