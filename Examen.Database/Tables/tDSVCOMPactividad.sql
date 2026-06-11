CREATE TABLE tDSVCOMPactividad
(
    activity_id          INT            NOT NULL IDENTITY(1,1),
    activity_description NVARCHAR(500)  NOT NULL,
    periodicity          NVARCHAR(50)   NOT NULL,
    duration             NVARCHAR(50)   NOT NULL,
    associated_skill     NVARCHAR(500)  NOT NULL,
    
    CONSTRAINT PK_tDSVCOMPactividad PRIMARY KEY (activity_id)
);
