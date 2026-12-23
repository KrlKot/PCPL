class Procedure:
    def __init__(self, ProcedureID, ProcedureName, ProcedureRunTime):
        self.ProcedureID = ProcedureID
        self.ProcedureName = ProcedureName
        self.ProcedureRunTime = ProcedureRunTime

class DataBase:
    def __init__(self, DataBaseID, DataBaseName):
        self.DataBaseID = DataBaseID
        self.DataBaseName = DataBaseName

class ProceduresOfBase:
    def __init__(self, DataBaseID, ProcedureID):
        self.DataBaseID = DataBaseID
        self.ProcedureID = ProcedureID


def GetProcedures():
    procedures = [
            Procedure(1, "ArchiveLogs",        150),
            Procedure(2, "BackupDatabase",     320),
            Procedure(3, "CleanTempTables",     45),
            Procedure(4, "UpdateStatistics",   210),
            Procedure(5, "GenerateReport",     500),
            Procedure(6, "SyncReplicas",       275),
    ]
    return procedures

def GetDatabases():
    databases = [
            DataBase(10, "AccountingDB"),
            DataBase(20, "HR_DataBase"),
            DataBase(30, "AnalyticsDB"),
        ]
    return databases

def GetProceduresOfBase():
    procedures_of_base = [
            ProceduresOfBase(10, 1),
            ProceduresOfBase(10, 2),
            ProceduresOfBase(10, 3),
            ProceduresOfBase(20, 4),
            ProceduresOfBase(20, 5),
            ProceduresOfBase(30, 6),
        ]
    return procedures_of_base

def query1(procedures_of_base, db_dict, proc_dict, key):
    return [(proc.ProcedureName, db_dict[pair.DataBaseID].DataBaseName)
            for pair in procedures_of_base
            for proc in [proc_dict[pair.ProcedureID]]
            if proc.ProcedureName[0:len(key)] == key and len(key) > 0]

def query2(databases, procedures_of_base, proc_dict):
    if len(databases) == 0:
        return "Базы данных не найдены"
    return [(db.DataBaseName, min((proc_dict[pair.ProcedureID].ProcedureRunTime
                for pair in procedures_of_base if pair.DataBaseID == db.DataBaseID), default = None))
            for db in databases]

def query3(databases, procedures_of_base, proc_dict):
    if len(databases) == 0:
        return "Базы данных не найдены"
    return sorted([(db.DataBaseName, [proc_dict[pair.ProcedureID].ProcedureName
                                        for pair in procedures_of_base
                                        if pair.DataBaseID == db.DataBaseID])
                    for db in databases],
                    key=lambda x: x[1])

def GetDicts(databases, procedures):
    db_dict = {db.DataBaseID: db for db in databases}
    proc_dict = {proc.ProcedureID: proc for proc in procedures}
    return db_dict, proc_dict

def main():
    procedures = GetProcedures()
    databases = GetDatabases()
    procedures_of_base = GetProceduresOfBase()

    db_dict, proc_dict = GetDicts(databases, procedures)

    result1 = query1(procedures_of_base, db_dict, proc_dict, "A")
    print(*result1, end ='\n\n')

    result2 = query2(databases, procedures_of_base, proc_dict)
    print(*result2, end ='\n\n')

    result3 = query3(databases, procedures_of_base, proc_dict)
    print(*result3)

if __name__ == '__main__':
    main()
