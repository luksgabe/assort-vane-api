-- Run in the Supabase SQL Editor as postgres. The API connects as the table owner.
START TRANSACTION;
SET LOCAL search_path = public;

DO $EFHistory$
BEGIN
    IF pg_catalog.to_regclass('"__EFMigrationsHistory"') IS NULL THEN
        BEGIN
            CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);
        EXCEPTION WHEN duplicate_schema OR duplicate_table OR duplicate_object OR unique_violation THEN
            NULL;
        END;
        ALTER TABLE "__EFMigrationsHistory" ENABLE ROW LEVEL SECURITY;
    END IF;
END $EFHistory$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE TABLE "Candidates" (
        "Id" uuid NOT NULL,
        "Name" text NOT NULL,
        "Category" text NOT NULL,
        "Marketplace" text NOT NULL,
        "Asin" text,
        "Ean" text,
        CONSTRAINT "PK_Candidates" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE TABLE "Users" (
        "Id" uuid NOT NULL,
        CONSTRAINT "PK_Users" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE TABLE "Offers" (
        "Id" uuid NOT NULL,
        "CandidateId" uuid NOT NULL,
        "Title" text NOT NULL,
        "ListedPrice" numeric NOT NULL,
        "ObservedAt" timestamp with time zone NOT NULL,
        "Seller" text,
        "SourceUrl" text,
        "Asin" text,
        CONSTRAINT "PK_Offers" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Offers_Candidates_CandidateId" FOREIGN KEY ("CandidateId") REFERENCES "Candidates" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE TABLE "Analyses" (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "FinalRecommendation_Text" text,
        "FinalRecommendation_Provider" text,
        "FinalRecommendation_Model" text,
        "IsCompleted" boolean NOT NULL,
        CONSTRAINT "PK_Analyses" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Analyses_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE TABLE "Identities" (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "Issuer" text NOT NULL,
        "Subject" text NOT NULL,
        CONSTRAINT "PK_Identities" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Identities_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE TABLE "AnalysisItem" (
        "Id" uuid NOT NULL,
        "AnalysisId" uuid NOT NULL,
        "CandidateId" uuid NOT NULL,
        "CandidateName" text NOT NULL,
        "Terms_UnitCost" numeric NOT NULL,
        "Terms_CommissionRate" numeric NOT NULL,
        "Terms_LogisticsCost" numeric NOT NULL,
        "Terms_OtherCosts" numeric NOT NULL,
        "Terms_TargetMargin" numeric NOT NULL,
        "Metrics_MinimumPrice" numeric,
        "Metrics_MaximumPrice" numeric,
        "Metrics_AveragePrice" numeric,
        "Metrics_MedianPrice" numeric,
        "Metrics_ContributionMargin" numeric,
        "Metrics_ContributionMarginRate" numeric,
        CONSTRAINT "PK_AnalysisItem" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_AnalysisItem_Analyses_AnalysisId" FOREIGN KEY ("AnalysisId") REFERENCES "Analyses" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_AnalysisItem_Candidates_CandidateId" FOREIGN KEY ("CandidateId") REFERENCES "Candidates" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE TABLE "ReviewedOffers" (
        "AnalysisItemId" uuid NOT NULL,
        "ConfirmedOffersId" uuid NOT NULL,
        CONSTRAINT "PK_ReviewedOffers" PRIMARY KEY ("AnalysisItemId", "ConfirmedOffersId"),
        CONSTRAINT "FK_ReviewedOffers_AnalysisItem_AnalysisItemId" FOREIGN KEY ("AnalysisItemId") REFERENCES "AnalysisItem" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_ReviewedOffers_Offers_ConfirmedOffersId" FOREIGN KEY ("ConfirmedOffersId") REFERENCES "Offers" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE INDEX "IX_Analyses_UserId" ON "Analyses" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE UNIQUE INDEX "IX_AnalysisItem_AnalysisId_CandidateId" ON "AnalysisItem" ("AnalysisId", "CandidateId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE INDEX "IX_AnalysisItem_CandidateId" ON "AnalysisItem" ("CandidateId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE INDEX "IX_Identities_UserId" ON "Identities" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE UNIQUE INDEX "UX_Identity_Issuer_Subject" ON "Identities" ("Issuer", "Subject");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE INDEX "IX_Offers_CandidateId" ON "Offers" ("CandidateId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    CREATE INDEX "IX_ReviewedOffers_ConfirmedOffersId" ON "ReviewedOffers" ("ConfirmedOffersId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema') THEN
    -- Keep new backend tables private from direct client access through the Data API.
    ALTER TABLE "Candidates" ENABLE ROW LEVEL SECURITY;
    ALTER TABLE "Users" ENABLE ROW LEVEL SECURITY;
    ALTER TABLE "Offers" ENABLE ROW LEVEL SECURITY;
    ALTER TABLE "Analyses" ENABLE ROW LEVEL SECURITY;
    ALTER TABLE "Identities" ENABLE ROW LEVEL SECURITY;
    ALTER TABLE "AnalysisItem" ENABLE ROW LEVEL SECURITY;
    ALTER TABLE "ReviewedOffers" ENABLE ROW LEVEL SECURITY;
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261222194512_InitialSchema', '11.0.1');
    END IF;
END $EF$;
COMMIT;
SELECT "MigrationId" FROM public."__EFMigrationsHistory" WHERE "MigrationId" = '20261222194512_InitialSchema';
