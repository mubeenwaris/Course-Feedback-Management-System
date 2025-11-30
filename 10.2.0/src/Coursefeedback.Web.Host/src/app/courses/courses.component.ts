import { ChangeDetectorRef, Component, Injector, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule, NgIf } from '@angular/common';
import { finalize } from 'rxjs/operators';
import { Table, TableModule } from 'primeng/table';
import { Paginator, PaginatorModule } from 'primeng/paginator';
import { LazyLoadEvent, PrimeTemplate } from 'primeng/api';
import { InputSwitchModule } from 'primeng/inputswitch';
import { DialogService } from 'primeng/dynamicdialog';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { PagedListingComponentBase } from '@shared/paged-listing-component-base';
import { LocalizePipe } from '@shared/pipes/localize.pipe';
import { CourseDto, CourseListRequest } from '@shared/models/course-feedback.models';
import { CourseFeedbackService } from '@shared/services/course-feedback.service';
import { CourseDialogComponent } from './course-dialog.component';

@Component({
    templateUrl: './courses.component.html',
    animations: [appModuleAnimation()],
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        TableModule,
        PrimeTemplate,
        NgIf,
        PaginatorModule,
        InputSwitchModule,
        LocalizePipe,
    ],
    providers: [DialogService],
})
export class CoursesComponent extends PagedListingComponentBase<CourseDto> {
    @ViewChild('dataTable', { static: true }) dataTable: Table;
    @ViewChild('paginator', { static: true }) paginator: Paginator;

    keyword = '';
    isActive: boolean | undefined = undefined;
    advancedFiltersVisible = false;

    constructor(
        injector: Injector,
        private courseService: CourseFeedbackService,
        private dialogService: DialogService,
        cd: ChangeDetectorRef
    ) {
        super(injector, cd);
    }

    createCourse(): void {
        const ref = this.dialogService.open(CourseDialogComponent, {
            data: { course: null },
            header: this.l('Create'),
            width: '500px',
        });

        ref.onClose.subscribe((shouldRefresh) => {
            if (shouldRefresh) {
                this.refresh();
            }
        });
    }

    editCourse(course: CourseDto): void {
        const ref = this.dialogService.open(CourseDialogComponent, {
            data: { course },
            header: this.l('Edit'),
            width: '500px',
        });

        ref.onClose.subscribe((shouldRefresh) => {
            if (shouldRefresh) {
                this.refresh();
            }
        });
    }

    deleteCourse(course: CourseDto): void {
        this.delete(course);
    }

    clearFilters(): void {
        this.keyword = '';
        this.isActive = undefined;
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

        const request: CourseListRequest = {
            keyword: this.keyword,
            isActive: this.isActive,
            sorting: this.primengTableHelper.getSorting(this.dataTable),
            skipCount: this.primengTableHelper.getSkipCount(this.paginator, event),
            maxResultCount: this.primengTableHelper.getMaxResultCount(this.paginator, event),
        };

        this.courseService
            .getCourses(request)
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

    protected delete(course: CourseDto): void {
        abp.message.confirm(this.l('AreYouSureWantToDelete', course.courseName), undefined, (result: boolean) => {
            if (!result) {
                return;
            }

            this.courseService.deleteCourse(course.id).subscribe(() => {
                abp.notify.success(this.l('SuccessfullyDeleted'));
                this.refresh();
            });
        });
    }
}
