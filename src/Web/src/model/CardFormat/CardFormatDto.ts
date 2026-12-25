
export interface CardFormatDto {
    guid:string;
    name: string;
    fac: number;
    bits: number;
    EvenParityLen: number;
    EvenParityLoc: number;
    OddParityLen: number;
    OddParityLoc: number;
    FacLen: number;
    FacLoc: number;
    CardNoLen: number;
    CardNoLoc: number;
    IssueCodeLen: number;
    issueCodeLoc: number;
    metadata:string | null;
    isActive:boolean;
    isDefault:boolean;
}