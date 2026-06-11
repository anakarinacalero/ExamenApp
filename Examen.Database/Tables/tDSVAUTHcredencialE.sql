CREATE TABLE tDSVAUTHcredencialE
(
    auth_id       INT           NOT NULL IDENTITY(1,1),
    email         NVARCHAR(255) NOT NULL,
    password_hash NVARCHAR(255) NOT NULL,
    is_active     BIT           NOT NULL CONSTRAINT DF_tDSVAUTHcredencialE_is_active  DEFAULT 1,
    created_at    DATETIME2     NOT NULL CONSTRAINT DF_tDSVAUTHcredencialE_created_at DEFAULT SYSDATETIME(),
    last_login_at DATETIME2     NULL,

    CONSTRAINT PK_tDSVAUTHcredencialE       PRIMARY KEY (auth_id),
    CONSTRAINT UQ_tDSVAUTHcredencialE_email UNIQUE      (email)
);
