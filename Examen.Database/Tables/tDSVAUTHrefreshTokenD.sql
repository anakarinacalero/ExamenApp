CREATE TABLE tDSVAUTHrefreshTokenD
(
    token_id   INT           NOT NULL IDENTITY(1,1),
    auth_id    INT           NOT NULL,
    token      NVARCHAR(500) NOT NULL,
    expires_at DATETIME2     NOT NULL,
    revoked_at DATETIME2     NULL,
    created_at DATETIME2     NOT NULL CONSTRAINT DF_tDSVAUTHrefreshTokenD_created_at DEFAULT SYSDATETIME(),

    CONSTRAINT PK_tDSVAUTHrefreshTokenD PRIMARY KEY (token_id),
    CONSTRAINT FK_tDSVAUTHrefreshTokenD_Auth
        FOREIGN KEY (auth_id)
        REFERENCES tDSVAUTHcredencialE (auth_id)
);
