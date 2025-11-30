import { ChangeDetectionStrategy, ChangeDetectorRef, Component, Injector, OnInit } from '@angular/core';
import { forkJoin } from 'rxjs';
import { AppComponentBase } from '@shared/app-component-base';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { LocalizePipe } from '@shared/pipes/localize.pipe';
import { CourseRatingSummaryDto } from '@shared/models/course-feedback.models';
import { CourseFeedbackService } from '@shared/services/course-feedback.service';

@Component({
    templateUrl: './home.component.html',
    animations: [appModuleAnimation()],
    changeDetection: ChangeDetectionStrategy.OnPush,
    standalone: true,
    imports: [LocalizePipe],
})
export class HomeComponent extends AppComponentBase implements OnInit {
    totalFeedbacks = 0;
    topCourses: CourseRatingSummaryDto[] = [];

    constructor(
        injector: Injector,
        private service: CourseFeedbackService,
        private cd: ChangeDetectorRef
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.loadDashboard();
    }

    private loadDashboard(): void {
        forkJoin({
            total: this.service.getTotalFeedbackCount(),
            top: this.service.getTopCourses(5),
        }).subscribe(({ total, top }) => {
            this.totalFeedbacks = total ?? 0;
            this.topCourses = top ?? [];
            this.cd.detectChanges();
        });
    }
}
