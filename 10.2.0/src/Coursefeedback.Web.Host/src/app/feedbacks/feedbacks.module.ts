import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { PaginatorModule } from 'primeng/paginator';
import { DropdownModule } from 'primeng/dropdown';
import { DynamicDialogModule } from 'primeng/dynamicdialog';
import { SharedModule } from '@shared/shared.module';
import { FeedbacksRoutingModule } from './feedbacks-routing.module';
import { FeedbacksComponent } from './feedbacks.component';
import { FeedbackDialogComponent } from './feedback-dialog.component';
import { FeedbackSettingDialogComponent } from './feedback-setting-dialog.component';

@NgModule({
    imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        TableModule,
        PaginatorModule,
        DropdownModule,
        DynamicDialogModule,
        SharedModule,
        FeedbacksRoutingModule,
        FeedbacksComponent,
        FeedbackDialogComponent,
        FeedbackSettingDialogComponent,
    ],
})
export class FeedbacksModule {}
