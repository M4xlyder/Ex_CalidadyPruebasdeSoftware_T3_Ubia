pipeline {
    agent any

    stages {
        stage('Clonar repositorio') {
            steps {
                echo 'Repositorio descargado por Jenkins'
                bat 'git --version'
            }
        }

        stage('Restaurar dependencias') {
            steps {
                bat 'dotnet restore MarcasBlancas.slnx'
            }
        }

        stage('Compilar') {
            steps {
                bat 'dotnet build MarcasBlancas.slnx --configuration Release --no-restore'
            }
        }

        stage('Ejecutar pruebas') {
            steps {
                bat 'dotnet test MarcasBlancas.slnx --configuration Release --no-build'
            }
        }

        stage('Publicar aplicación') {
            steps {
                bat 'dotnet publish MarcasBlancasWeb/MarcasBlancasWeb.csproj --configuration Release --output publish'
            }
        }
    }

    post {
        success {
            echo 'Pipeline ejecutado correctamente'

            archiveArtifacts(
                artifacts: 'publish/**/*',
                fingerprint: true
            )
        }

        failure {
            echo 'El pipeline presentó errores'
        }

        always {
            echo 'Proceso de integración continua finalizado'
        }
    }
}