CREATE TABLE tDSVEXAMresultadoSesion
(
    resultado_id           INT           NOT NULL IDENTITY(1,1),
    sesion_id              INT           NOT NULL,
    user_id                INT           NOT NULL,
    total_score            DECIMAL(4,2)  NOT NULL,
    global_level           NVARCHAR(30)  NOT NULL,
    passed                 BIT           NOT NULL,
    total_duration_seconds INT           NOT NULL,
    skill_comment          NVARCHAR(MAX) NULL,

    CONSTRAINT PK_tDSVEXAMresultadoSesion
        PRIMARY KEY (resultado_id),

    CONSTRAINT FK_tDSVEXAMresultadoSesion_Sesion
        FOREIGN KEY (sesion_id)
        REFERENCES tDSVEXAMsesionE (sesion_id),

    CONSTRAINT FK_tDSVEXAMresultadoSesion_Usuario
        FOREIGN KEY (user_id)
        REFERENCES tDSVUSRusuarioE (user_id),

    CONSTRAINT UQ_tDSVEXAMresultadoSesion_sesion
        UNIQUE (sesion_id)
);
