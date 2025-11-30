export interface PagedResultDto<T> {
    items: T[];
    totalCount: number;
}

export interface CourseDto {
    id: number;
    courseName: string;
    instructorName: string;
    isActive: boolean;
}

export interface CreateUpdateCourseDto {
    id?: number;
    courseName: string;
    instructorName: string;
    isActive: boolean;
}

export interface CourseListRequest {
    keyword?: string;
    isActive?: boolean;
    sorting?: string;
    skipCount: number;
    maxResultCount: number;
}

export interface FeedbackDto {
    id: number;
    courseId: number;
    courseName?: string;
    studentName: string;
    comment: string;
    rating: number;
    createdDate: string;
    proofFileName?: string;
    proofFilePath?: string;
}

export interface CreateUpdateFeedbackDto {
    id?: number;
    courseId: number;
    studentName: string;
    comment: string;
    rating: number;
    proofFileName?: string;
    proofFilePath?: string;
}

export interface FeedbackListRequest {
    courseId?: number;
    keyword?: string;
    minRating?: number;
    maxRating?: number;
    fromDate?: string;
    toDate?: string;
    sorting?: string;
    skipCount: number;
    maxResultCount: number;
}

export interface CourseRatingSummaryDto {
    courseId: number;
    courseName: string;
    averageRating: number;
    feedbackCount: number;
}

export interface FeedbackSettingDto {
    maxFeedbackPerCourse: number;
}

export interface UploadProofFileOutput {
    fileName: string;
    filePath: string;
    fileUrl: string;
}
