CREATE TABLE tDSVCOMPpregunta
(
    competency_id   INT             NOT NULL,
    question_text   NVARCHAR(MAX)   NOT NULL,
    generated_at    DATETIME2       NOT NULL CONSTRAINT DF_tDSVCOMPpregunta_generated_at DEFAULT SYSDATETIME(),
    model_used      NVARCHAR(100)   NULL,

    CONSTRAINT PK_tDSVCOMPpregunta PRIMARY KEY (competency_id),
    CONSTRAINT FK_tDSVCOMPpregunta_Competencia
        FOREIGN KEY (competency_id)
        REFERENCES tDSVCOMPmatrizCompetencias (competency_id)
);
