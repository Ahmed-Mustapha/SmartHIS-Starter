-- =====================================================================
-- Smart HIS – Medication Safety & Pregnancy Alert System
-- Database setup script (schema + FICTIONAL training dataset)
-- PostgreSQL 13+
--
-- IMPORTANT: Every medication below is a made-up training record.
-- Names, categories and safety messages are fictional and must NOT be
-- used for real clinical decisions.
--
-- Safe to re-run: drops and recreates all four tables.
-- =====================================================================

DROP TABLE IF EXISTS prescription_items;
DROP TABLE IF EXISTS prescriptions;
DROP TABLE IF EXISTS medications;
DROP TABLE IF EXISTS patients;

-- ---------------------------------------------------------------------
-- Table 1: patients
-- ---------------------------------------------------------------------
CREATE TABLE patients (
    patient_id        SERIAL PRIMARY KEY,
    hospital_number   VARCHAR(30)  UNIQUE NOT NULL,
    full_name         VARCHAR(150) NOT NULL,
    gender            VARCHAR(15)  NOT NULL
        CHECK (gender IN ('Female', 'Male')),
    pregnancy_status  VARCHAR(20)  NOT NULL DEFAULT 'Unknown'
        CHECK (pregnancy_status IN ('Pregnant', 'Not Pregnant', 'Unknown', 'Not Applicable'))
);

-- ---------------------------------------------------------------------
-- Table 2: medications
-- pregnancy_status uses controlled values only.
-- ---------------------------------------------------------------------
CREATE TABLE medications (
    medication_id       SERIAL PRIMARY KEY,
    medication_name     VARCHAR(150) NOT NULL,
    category            VARCHAR(100),
    pregnancy_status    VARCHAR(30)  NOT NULL DEFAULT 'Unknown'
        CHECK (pregnancy_status IN ('Warning', 'Caution', 'No warning recorded', 'Unknown')),
    safety_message      TEXT,
    information_source  TEXT
);

CREATE INDEX idx_medications_name ON medications (LOWER(medication_name));

-- ---------------------------------------------------------------------
-- Table 3: prescriptions
-- ---------------------------------------------------------------------
CREATE TABLE prescriptions (
    prescription_id    SERIAL PRIMARY KEY,
    patient_id         INTEGER NOT NULL REFERENCES patients(patient_id),
    prescription_date  TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    doctor_name        VARCHAR(150)
);

-- ---------------------------------------------------------------------
-- Table 4: prescription_items
-- ---------------------------------------------------------------------
CREATE TABLE prescription_items (
    item_id          SERIAL PRIMARY KEY,
    prescription_id  INTEGER NOT NULL REFERENCES prescriptions(prescription_id) ON DELETE CASCADE,
    medication_id    INTEGER NOT NULL REFERENCES medications(medication_id),
    dosage           VARCHAR(100),
    instructions     TEXT
);

-- =====================================================================
-- FICTIONAL TRAINING DATA
-- =====================================================================

-- Patients: one test case for every branch of the alert logic.
INSERT INTO patients (hospital_number, full_name, gender, pregnancy_status) VALUES
    ('HN-0001', 'Amina Yusuf (Training)',    'Female', 'Pregnant'),        -- alerts must fire
    ('HN-0002', 'Fadumo Hassan (Training)',  'Female', 'Not Pregnant'),    -- no pregnancy alert
    ('HN-0003', 'Hodan Ali (Training)',      'Female', 'Unknown'),         -- prompt to verify pregnancy status
    ('HN-0004', 'Ahmed Warsame (Training)',  'Male',   'Not Applicable'),  -- no pregnancy alert
    ('HN-0005', 'Sahra Abdi (Training)',     'Female', 'Pregnant'),        -- second pregnant case
    ('HN-0006', 'Ifrah Mohamed (Training)',  'Female', 'Not Pregnant'),
    ('HN-0007', 'Mohamed Farah (Training)',  'Male',   'Not Applicable'),
    ('HN-0008', 'Khadra Omar (Training)',    'Female', 'Unknown');

-- Medications: fictional names, covering all four controlled statuses.
INSERT INTO medications (medication_name, category, pregnancy_status, safety_message, information_source) VALUES
    -- Warning
    ('Teratozine 10 mg tablet',      'Anticoagulant (fictional)',     'Warning',
     'TRAINING DATA: Recorded pregnancy warning. Avoid in pregnancy unless a specialist approves; consider an alternative.',
     'Fictional competition dataset v1'),
    ('Fetovastin 20 mg tablet',      'Lipid-lowering (fictional)',    'Warning',
     'TRAINING DATA: Recorded pregnancy warning. Not to be prescribed to pregnant patients in this training scenario.',
     'Fictional competition dataset v1'),
    ('Retinomax 40 mg capsule',      'Dermatology (fictional)',       'Warning',
     'TRAINING DATA: Recorded pregnancy warning. Pregnancy must be ruled out before prescribing.',
     'Fictional competition dataset v1'),
    ('Valprolex 500 mg tablet',      'Anticonvulsant (fictional)',    'Warning',
     'TRAINING DATA: Recorded pregnancy warning. Refer to specialist before any prescription in pregnancy.',
     'Fictional competition dataset v1'),

    -- Caution
    ('Ibufenol 400 mg tablet',       'Analgesic (fictional)',         'Caution',
     'TRAINING DATA: Use with caution in pregnancy. Review gestational stage and use the lowest effective dose for the shortest time.',
     'Fictional competition dataset v1'),
    ('Cortiprane 5 mg tablet',       'Corticosteroid (fictional)',    'Caution',
     'TRAINING DATA: Use with caution in pregnancy. Weigh benefit against risk and document the decision.',
     'Fictional competition dataset v1'),
    ('Fluconix 150 mg capsule',      'Antifungal (fictional)',        'Caution',
     'TRAINING DATA: Use with caution in pregnancy. Consider a topical alternative first.',
     'Fictional competition dataset v1'),

    -- No warning recorded
    ('Paracetin 500 mg tablet',      'Analgesic (fictional)',         'No warning recorded',
     'TRAINING DATA: No pregnancy warning is recorded in this dataset. This does not prove the medication is safe; apply clinical judgement.',
     'Fictional competition dataset v1'),
    ('Amoxiclan 250 mg capsule',     'Antibiotic (fictional)',        'No warning recorded',
     'TRAINING DATA: No pregnancy warning is recorded in this dataset. This does not prove the medication is safe; apply clinical judgement.',
     'Fictional competition dataset v1'),
    ('Ferrofol 200 mg tablet',       'Supplement (fictional)',        'No warning recorded',
     'TRAINING DATA: No pregnancy warning is recorded in this dataset.',
     'Fictional competition dataset v1'),

    -- Unknown
    ('Novaprex 25 mg tablet',        'Antihypertensive (fictional)',  'Unknown',
     NULL,
     NULL),
    ('Zentrolam 1 mg tablet',        'Anxiolytic (fictional)',        'Unknown',
     'TRAINING DATA: Pregnancy safety information has not been reviewed.',
     NULL),
    ('Glucarex 850 mg tablet',       'Antidiabetic (fictional)',      'Unknown',
     NULL,
     'Fictional competition dataset v1');

-- One sample saved prescription so the history page is not empty.
INSERT INTO prescriptions (patient_id, doctor_name)
    SELECT patient_id, 'Dr. Training' FROM patients WHERE hospital_number = 'HN-0002';
INSERT INTO prescription_items (prescription_id, medication_id, dosage, instructions)
    SELECT p.prescription_id, m.medication_id, '1 capsule (250 mg)', 'Three times daily after meals for 5 days'
    FROM prescriptions p, medications m
    WHERE m.medication_name = 'Amoxiclan 250 mg capsule'
    LIMIT 1;

-- Quick check
SELECT pregnancy_status, COUNT(*) AS medications FROM medications GROUP BY pregnancy_status ORDER BY 1;
