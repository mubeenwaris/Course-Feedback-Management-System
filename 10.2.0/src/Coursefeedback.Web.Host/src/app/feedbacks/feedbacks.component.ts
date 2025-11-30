import { ChangeDetectorRef, Component, Injector, OnInit, ViewChild } from '@angular/core';
import { CommonModule, NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs/operators';
import { Table, TableModule } from 'primeng/table';
import { Paginator, PaginatorModule } from 'primeng/paginator';
import { PrimeTemplate, LazyLoadEvent } from 'primeng/api';
import { DropdownModule } from 'primeng/dropdown';
import { DialogService } from 'primeng/dynamicdialog';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { PagedListingComponentBase } from '@shared/paged-listing-component-base';
import { LocalizePipe } from '@shared/pipes/localize.pipe';
import { CourseDto, FeedbackDto, FeedbackListRequest, FeedbackSettingDto } from '@shared/models/course-feedback.models';
import { CourseFeedbackService } from '@shared/services/course-feedback.service';
import { FeedbackDialogComponent } from './feedback-dialog.component';
import { FeedbackSettingDialogComponent } from './feedback-setting-dialog.component';
import { AppConsts } from '@shared/AppConsts';

@Component({
    templateUrl: './feedbacks.component.html',
    animations: [appModuleAnimation()],
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        TableModule,
        PaginatorModule,
        PrimeTemplate,
        NgIf,
        NgFor,
        DropdownModule,
        LocalizePipe,
    ],
    providers: [DialogService],
})
export class FeedbacksComponent extends PagedListingComponentBase<FeedbackDto> implements OnInit {
    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;

    keyword = '';
    courseId?: number;
    minRating?: number;
    maxRating?: number;
    fromDate?: string;
    toDate?: string;
    courses: CourseDto[] = [];
    feedbackSetting?: FeedbackSettingDto;
    advancedFiltersVisible = false;

    constructor(
        injector: Injector,
        private service: CourseFeedbackService,
        private dialogService: DialogService,
        cd: ChangeDetectorRef
    ) {
        super(injector, cd);
    }

    ngOnInit(): void {
        this.loadCoursesLookup();
        this.loadSetting();
    }

    createFeedback(): void {
        const ref = this.dialogService.open(FeedbackDialogComponent, {
            data: { feedback: null, courses: this.courses },
            width: '600px',
            header: this.l('Create'),
        });

        ref.onClose.subscribe((shouldRefresh) => {
            if (shouldRefresh) {
                this.refresh();
            }
        });
    }

    editFeedback(feedback: FeedbackDto): void {
        const ref = this.dialogService.open(FeedbackDialogComponent, {
            data: { feedback, courses: this.courses },
            width: '600px',
            header: this.l('Edit'),
        });

        ref.onClose.subscribe((shouldRefresh) => {
            if (shouldRefresh) {
                this.refresh();
            }
        });
    }

    openSettingDialog(): void {
        const ref = this.dialogService.open(FeedbackSettingDialogComponent, {
            data: { setting: this.feedbackSetting },
            header: this.l('Settings'),
            width: '400px',
        });

        ref.onClose.subscribe((updated) => {
            if (updated) {
                this.loadSetting();
            }
        });
    }

    clearFilters(): void {
        this.keyword = '';
        this.courseId = undefined;
        this.minRating = undefined;
        this.maxRating = undefined;
        this.fromDate = undefined;
        this.toDate = undefined;
        this.list();
    }

    list(event?: LazyLoadEvent): void {
        if (this.primengTableHelper.shouldResetPaging(event)) {
            this.paginator.changePage(0);

            if (this.primengTableHelper.records && this.primengTableHelper.records.length > 0) {
                return;
            }
        }

        this.primengTableHelper.showLoadingIndicator();

        const request: FeedbackListRequest = {
            courseId: this.courseId,
            keyword: this.keyword,
            minRating: this.minRating,
            maxRating: this.maxRating,
            fromDate: this.fromDate,
            toDate: this.toDate,
            sorting: this.primengTableHelper.getSorting(this.dataTable),
            skipCount: this.primengTableHelper.getSkipCount(this.paginator, event),
            maxResultCount: this.primengTableHelper.getMaxResultCount(this.paginator, event),
        };

        this.service
            .getFeedbacks(request)
            .pipe(
                finalize(() => {
                    this.primengTableHelper.hideLoadingIndicator();
                })
            )
            .subscribe((result) => {
                this.primengTableHelper.totalRecordsCount = result.totalCount;
                this.primengTableHelper.records = result.items;
                this.cd.detectChanges();
            });
    }

    trackByCourseId(_: number, course: CourseDto): number {
        return course.id;
    }

    getFileUrl(relativePath: string): string {
        if (!relativePath) {
            return '#';
        }

        if (relativePath.startsWith('http')) {
            return relativePath;
        }

        return `${AppConsts.remoteServiceBaseUrl}${relativePath}`;
    }

    deleteFeedback(feedback: FeedbackDto): void {
        this.delete(feedback);
    }

    protected delete(feedback: FeedbackDto): void {
        abp.message.confirm(this.l('AreYouSureWantToDelete', feedback.studentName), undefined, (result: boolean) => {
            if (!result) {
                return;
            }

            this.service.deleteFeedback(feedback.id).subscribe(() => {
                abp.notify.success(this.l('SuccessfullyDeleted'));
                this.refresh();
            });
        });
    }

    private loadCoursesLookup(): void {
        const request = {
            keyword: '',
            isActive: true,
            sorting: 'courseName',
            skipCount: 0,
            maxResultCount: 1000,
        };

        this.service.getCourses(request).subscribe((result) => {
            this.courses = result.items;
        });
    }

    private loadSetting(): void {
        this.service.getFeedbackSetting().subscribe((value) => {
            this.feedbackSetting = value;
        });
    }
}

