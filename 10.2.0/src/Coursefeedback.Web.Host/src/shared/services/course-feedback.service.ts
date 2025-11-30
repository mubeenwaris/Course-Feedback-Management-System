import { HttpClient, HttpParams } from '@angular/common/http';
import { Inject, Injectable, Optional } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '@shared/service-proxies/service-proxies';
import { AppConsts } from '@shared/AppConsts';
import {
    CourseDto,
    CourseListRequest,
    CourseRatingSummaryDto,
    CreateUpdateCourseDto,
    CreateUpdateFeedbackDto,
    FeedbackDto,
    FeedbackListRequest,
    FeedbackSettingDto,
    PagedResultDto,
    UploadProofFileOutput,
} from '@shared/models/course-feedback.models';

@Injectable({ providedIn: 'root' })
export class CourseFeedbackService {
    private baseUrl = '';

    constructor(
        private http: HttpClient,
        @Optional() @Inject(API_BASE_URL) baseUrl?: string
    ) {
        this.baseUrl = baseUrl ?? AppConsts.remoteServiceBaseUrl ?? '';
    }

    //#region Course APIs
    getCourses(input: CourseListRequest): Observable<PagedResultDto<CourseDto>> {
        const url = `${this.baseUrl}/api/services/app/Course/GetAll`;
        const params = this.buildQueryParams({
            Keyword: input.keyword,
            IsActive: input.isActive,
            Sorting: input.sorting,
            SkipCount: input.skipCount,
            MaxResultCount: input.maxResultCount,
        });
        return this.http.get<PagedResultDto<CourseDto>>(url, { params });
    }

    createCourse(input: CreateUpdateCourseDto): Observable<CourseDto> {
        const url = `${this.baseUrl}/api/services/app/Course/Create`;
        return this.http.post<CourseDto>(url, input);
    }

    updateCourse(input: CreateUpdateCourseDto): Observable<CourseDto> {
        const url = `${this.baseUrl}/api/services/app/Course/Update`;
        return this.http.put<CourseDto>(url, input);
    }

    deleteCourse(id: number): Observable<void> {
        const url = `${this.baseUrl}/api/services/app/Course/Delete`;
        const params = this.buildQueryParams({ Id: id });
        return this.http.delete<void>(url, { params });
    }
    //#endregion

    //#region Feedback APIs
    getFeedbacks(input: FeedbackListRequest): Observable<PagedResultDto<FeedbackDto>> {
        const url = `${this.baseUrl}/api/services/app/Feedback/GetAll`;
        const params = this.buildQueryParams({
            CourseId: input.courseId,
            Keyword: input.keyword,
            MinRating: input.minRating,
            MaxRating: input.maxRating,
            FromDate: input.fromDate,
            ToDate: input.toDate,
            Sorting: input.sorting,
            SkipCount: input.skipCount,
            MaxResultCount: input.maxResultCount,
        });
        return this.http.get<PagedResultDto<FeedbackDto>>(url, { params });
    }

    createFeedback(input: CreateUpdateFeedbackDto): Observable<FeedbackDto> {
        const url = `${this.baseUrl}/api/services/app/Feedback/Create`;
        return this.http.post<FeedbackDto>(url, input);
    }

    updateFeedback(input: CreateUpdateFeedbackDto): Observable<FeedbackDto> {
        const url = `${this.baseUrl}/api/services/app/Feedback/Update`;
        return this.http.put<FeedbackDto>(url, input);
    }

    deleteFeedback(id: number): Observable<void> {
        const url = `${this.baseUrl}/api/services/app/Feedback/Delete`;
        const params = this.buildQueryParams({ Id: id });
        return this.http.delete<void>(url, { params });
    }

    getTopCourses(top = 5): Observable<CourseRatingSummaryDto[]> {
        const url = `${this.baseUrl}/api/services/app/Feedback/GetTopCourses`;
        const params = this.buildQueryParams({ top });
        return this.http.get<CourseRatingSummaryDto[]>(url, { params });
    }

    getTotalFeedbackCount(): Observable<number> {
        const url = `${this.baseUrl}/api/services/app/Feedback/GetTotalFeedbackCount`;
        return this.http.get<number>(url);
    }

    uploadProof(file: File): Observable<UploadProofFileOutput> {
        const url = `${this.baseUrl}/api/feedback-files/upload`;
        const formData = new FormData();
        formData.append('file', file);
        return this.http.post<UploadProofFileOutput>(url, formData);
    }
    //#endregion

    //#region Settings
    getFeedbackSetting(): Observable<FeedbackSettingDto> {
        const url = `${this.baseUrl}/api/services/app/Configuration/GetFeedbackSetting`;
        return this.http.get<FeedbackSettingDto>(url);
    }

    updateFeedbackSetting(input: FeedbackSettingDto): Observable<void> {
        const url = `${this.baseUrl}/api/services/app/Configuration/UpdateFeedbackSetting`;
        return this.http.post<void>(url, input);
    }
    //#endregion

    private buildQueryParams(source: Record<string, string | number | boolean | undefined>): HttpParams {
        let params = new HttpParams();
        Object.keys(source).forEach((key) => {
            const value = source[key];
            if (value === undefined || value === null) {
                return;
            }
            params = params.set(key, value as any);
        });
        return params;
    }
}
