CREATE TABLE tDSVCOMPmatrizCompetencias
(
    competency_id     INT            NOT NULL IDENTITY(1,1),
    job_position      NVARCHAR(100)  NOT NULL,
    category          NVARCHAR(100)  NOT NULL,
    subcategory       NVARCHAR(200)  NOT NULL,
    skill             NVARCHAR(500)  NOT NULL,
    competency_level  NVARCHAR(50)   NULL,
    skill_comment     NVARCHAR(500)  NOT NULL,
    weight            DECIMAL(5,2)   NOT NULL CONSTRAINT DF_tDSVCOMPmatrizCompetencias_weight DEFAULT 1.00,

    CONSTRAINT PK_tDSVCOMPmatrizCompetencias PRIMARY KEY (competency_id)
);
