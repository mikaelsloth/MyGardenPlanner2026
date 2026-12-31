EventId-tildeling (nye):

EventId | Fil | Metode |
--------|-----|------- |
1001 | ExternalLogin.razor.cs | UserLoggedIn |
1002 | Login.razor.cs | PasswordLoginSucceeded |
1003 | ExternalLogin.razor.cs | UserCreatedAccount |
1004 | LoginWith2fa.razor.cs | UserLoggedIn |
1008 | Login.razor.cs | PasswordLoginAccountLockedOut |
1005 | LoginWithRecoveryCode.razor.cs | UserLoggedIn |
1009 | LoginWith2fa.razor.cs | TwoFactorLoginAccountLockedOut |
1010 | LoginWith2fa.razor.cs | InvalidAuthenticatorCodeEntered |
1011 | LoginWithRecoveryCode.razor.cs | RecoveryCodeLoginAccountLockedOut |
1013 | LoginWithRecoveryCode.razor.cs | InvalidRecoveryCodeEntered |
1014 | ResetAuthenticator.razor.cs | AuthenticatorKeyReset |
1015 | EnableAuthenticator.razor.cs | TwoFactorEnabled |
1016 | Disable2fa.razor.cs | TwoFactorDisabled |
1017 | GenerateRecoveryCodes.razor.cs | RecoveryCodesGenerated |
1018 | ChangePassword.razor.cs | PasswordChanged |
1019 | DeletePersonalData.razor.cs | UserSelfDeleted |
1020 | IdentityComponentsEndpointRouteBuilderExtensions.cs | PersonalDataDownloadRequested |
1021 | IdentityBootstrapSeeder.cs | NoInitialAdminConfigured |
1022 | RoleElevationExpirySweepService.cs | SweepFailed |
1023 | RateLimitingServicesExtensions.cs | RateLimitExceeded |
1024 | SmtpSecurityEmailSender.cs | NoRecipientsConfigured |
1025 | SmtpSecurityEmailSender.cs | SmtpHostNotConfigured |
1026 | Register.razor.cs | UserCreatedAccountWithPassword |
1027 | JitElevationService.cs | ElevationRequested |
1028 | JitElevationService.cs | ElevationRequestPolicyMisconfigured |
1029 | JitElevationService.cs | ElevationRequestMinutesOutOfRange |
1030 | JitElevationService.cs | ElevationRequestUnknownRole |
1031 | JitElevationService.cs | ElevationApproved |
1032 | JitElevationService.cs | ElevationRejected |
1033 | JitElevationService.cs | ElevationSelfActionRejected |
1034 | JitElevationService.cs | ElevationInvalidStatusForAction |
1035 | StepUpReAuthModal.razor.cs | WrongPasswordAttempt |
1036 | StepUpReAuthModal.razor.cs | InvalidTwoFactorCodeAttempt |
1037 | StepUpReAuthModal.razor.cs | ReAuthenticationSucceeded |
1038 | StepUpReAuthModal.razor.cs | CurrentUserCouldNotBeResolved |
1039 | AdminActionRateLimiter.cs | AdminActionRateLimited |
1040 | AdminActionRateLimiter.cs | RateLimiterRebuilt |
1041 | ReloadableLoginRateLimiter.cs | RateLimiterRebuilt |
1042 | AuditLogExportPanel.razor.cs | ExportRequested |
1043 | AuditLogExportPanel.razor.cs | ExportHardLimitExceeded |
1044 | AuditLogExportPanel.razor.cs | ExportSoftLimitThresholdReached |
1045 | AuditLogExportPanel.razor.cs | ExportDownloadTriggered |
1046 | AuditLogExportPanel.razor.cs | ExportCurrentUserCouldNotBeResolved |
1047 | AuditLogEndpointsExtension.cs | ExportEndpointForbidden |
1048 | AuditLogEndpointsExtension.cs | ExportEndpointTokenInvalid |
1049 | AuditLogEndpointsExtension.cs | ExportEndpointRateLimited |
1050 | AuditLogEndpointsExtension.cs | ExportEndpointUnknownFormat |
1051 | AuditLogEndpointsExtension.cs | ExportEndpointHardLimitExceeded |
1052 | AuditLogEndpointsExtension.cs | ExportEndpointSucceeded |
1053 | SubscriptionTierAdminService.cs | TierUpdated |
1054 | SubscriptionTierAdminService.cs | TierUpdateNotFound |
1055 | GardenVolumeDiscountAdminService.cs | VolumeDiscountTierSaved |
1056 | GardenVolumeDiscountAdminService.cs | VolumeDiscountTierNotFound |
1057 | GardenVolumeDiscountAdminService.cs | VolumeDiscountTierDuplicateMinGardens |
1058 | GardenVolumeDiscountAdminService.cs | VolumeDiscountTierDeleted |
1059 | GardenVolumeDiscountAdminService.cs | VolumeDiscountsResetToDefault |
1060 | SubscriptionAddOnAdminService.cs | AddOnSaved |
1061 | SubscriptionAddOnAdminService.cs | AddOnDuplicateType |
1062 | SubscriptionAddOnAdminService.cs | AddOnNotFound |
1063 | SubscriptionAddOnAdminService.cs | AddOnDeleted |
1064 | SubscriptionAddOnAdminService.cs | AddOnsResetToDefault |
1065 | Program.cs | StartupEnvironment |
1066 | AddOnEditor.razor.cs | AddOnUpdateFailed |
1067 | AddOnEditor.razor.cs | AddOnCreateFailed |
1068 | AddOnEditor.razor.cs | AddOnDeleteFailed |
1069 | BasePriceMatrixEditor.razor.cs | TierPriceUpdateFailed |
1070 | VolumeDiscountEditor.razor.cs | VolumeDiscountUpdateFailed |
1071 | VolumeDiscountEditor.razor.cs | VolumeDiscountCreateFailed |
1072 | VolumeDiscountEditor.razor.cs | VolumeDiscountDeleteFailed |
1073 | JitElevationPolicyEditor.razor.cs | JitPolicySaveFailed |
1074 | ReAuthenticationPolicyEditor.razor.cs | ReAuthPolicySaveFailed |
1075 | ReAuthFailureTrackerEditor.razor.cs | ReAuthFailureTrackerPolicySaveFailed |
1076 | AdminApiRateLimitEditor.razor.cs | AdminApiRateLimitPolicySaveFailed |
1077 | LoginRateLimitEditor.razor.cs | LoginRateLimitPolicySaveFailed |
1078 | JitElevationRequestForm.razor.cs | JitElevationRequestSubmitFailed |
1079 | JitElevationApprovalQueue.razor.cs | JitElevationApprovalFailed |
1080 | JitElevationApprovalQueue.razor.cs | JitElevationRejectionFailed |
1081 | AccountDeletionService.cs | AccountDataDeleted |
1082 | AccountDeletionService.cs | AccountDeletionBlocked |
1083 | DeletePersonalData.razor.cs | UserDeleteFailed |
1100 | OnboardingService.cs | SandboxGardenCreated |
1101 | OnboardingService.cs | PaidGardenProvisioned |
1102 | OnboardingService.cs | InvitationCreated |
1103 | OnboardingService.cs | InvitationCreationRejected |
1104 | OnboardingService.cs | InvitationRevoked |
1105 | OnboardingService.cs | CheckoutDraftSaved |
1106 | OnboardingService.cs | CheckoutDraftProvisioned |
1107 | OnboardingService.cs | CheckoutDraftProvisionFailed |
1108 | OnboardingService.cs | InvitationAccepted |
1109 | OnboardingService.cs | InvitationAcceptanceRejected |
1130 | AuditLogExportJobPolicyEditor.razor.cs | ExportJobPolicySaveFailed |
1133 | SmtpSecurityEmailSender.cs | SendFailed |
1134 | SmtpSecurityEmailSender.cs | SendTimedOut |
1135 | JitElevationService.cs | ElevationRequestReasonMissing
1136 | JitElevationApprovalQueue.razor.cs | JitElevationApprovalUnexpectedFailure
1137 | JitElevationApprovalQueue.razor.cs | JitElevationRejectionUnexpectedFailure
1138 | JitElevationApprovalQueue.razor.cs | JitElevationApprovalLoadFailed
1139 | JitElevationRequestForm.razor.cs | JitElevationRequestUnexpectedFailure
1140 | JitElevationRequestForm.razor.cs | JitElevationRequestsLoadFailed
1141 | JitElevationService.cs | ElevationConcurrentDecisionRejected
1142 | JitElevationService.cs | ElevationRequestAlreadyMember
1143 | JitElevationService.cs | ElevationRequestAlreadyOpen
1144 | JitElevationService.cs | ElevationApproverNotRoleMember
1145 | JitElevationService.cs | ElevationRequestExpired
1146 | RoleElevationExpirySweepService.cs | JitPendingRequestsCancelled
1147 | JitElevationService.cs | ElevationCancelledByRequester
1148 | JitElevationService.cs | ElevationCancelNotOwner
1149 | JitElevationRequestForm.razor.cs | JitElevationRequestCancelFailed
1150 | JitElevationRequestForm.razor.cs | JitElevationRequestCancelUnexpectedFailure
1151 | GardenVolumeDiscountAdminService.cs | VolumeDiscountTierMaxBelowMin
1152 | GardenVolumeDiscountAdminService.cs | VolumeDiscountTierOverlap
1153 | GardenVolumeDiscountAdminService.cs | VolumeDiscountTierOpenNotTop
1154 | GardenVolumeDiscountAdminService.cs | VolumeDiscountPreviousTopClosed
1155 | GardenVolumeDiscountAdminService.cs | VolumeDiscountNewTopReopened
1156 | AuditLogExportJobService.cs | EnqueueRowLimitExceeded
1157 | AuditLogExportPanel.razor.cs | ExportXlsxLimitExceeded
1158 | AuditLogEndpointsExtension.cs | ExportEndpointXlsxLimitExceeded
1159 | AuditLogExportJobService.cs | EnqueueXlsxLimitExceeded
1160 | AccountDeletionService.cs | GardenOwnershipTransferred |
1161 | AccountDeletionService.cs | GardenOwnershipResolutionRejected |
1162 | AccountDeletionService.cs | GardensRetainedForRestore |
1163 | OnboardingService.cs | GardenRestored |
1164 | OnboardingService.cs | GardenRestoreRejected |
1165 | GardenRestoreExpirySweepService.cs | ExpiredGardensPurged |
1166 | GardenRestoreExpirySweepService.cs | StaleRestoreTicketsRemoved |
1167 | GardenRestoreExpirySweepService.cs | SweepFailed |
1168 | IdentityComponentsEndpointRouteBuilderExtensions.cs | AccountBackupDownloaded |
1169 | AccountDeletionService.cs | SoftDeleteActorEmailsCleared |
1170 | AdminSoftDeleteActorScrubber.cs | AdminActorEmailClearFailed |
1171 | SmtpUserEmailSender.cs | SmtpHostNotConfigured |
1172 | SmtpUserEmailSender.cs | InvalidRecipient |
1173 | SmtpUserEmailSender.cs | SendFailed |
1174 | SmtpUserEmailSender.cs | SendTimedOut |
1175 | AccountDeletionService.cs | OwnershipNotificationFailed |
1176 | AccountDeletionService.cs | OwnershipRecipientHasNoEmail |
1177 | OwnershipTransferNotifier.cs | NotificationSent |
1178 | OwnershipTransferNotifier.cs | NotificationNotSent |
1179 | BackupEmailChallengeSweepService.cs | ExpiredRowsPurged |
1180 | BackupEmailChallengeSweepService.cs | SweepFailed |
1181 | BackupEmailChallengeService.cs | CodeSent |
1182 | BackupEmailChallengeService.cs | CodeNotSent |
1183 | BackupEmailChallengeService.cs | CodeRequestThrottled |
1184 | BackupEmailChallengeService.cs | WrongCodeEntered |
1185 | BackupEmailChallengeService.cs | CodeVerified |
1186 | BackupImportService.cs | GardenImportedFromBackup |
1187 | BackupImportService.cs | GardenOverwrittenFromBackup |
1188 | BackupImportService.cs | ImportRejected |
1189 | BackupImportService.cs | ImportProofRejected |
1190 | ConfirmEmailChange.razor.cs | EmailChanged |
1191 | ConfirmEmailChange.razor.cs | EmailChangeFailed |
1192 | ConfirmEmailChange.razor.cs | UserNameUpdateFailed |
1193 | TwoFactorAuthentication.razor.cs | BrowserForgotten |
1194 | EnableAuthenticator.razor.cs | InvalidVerificationCodeEntered |
1195 | EnableAuthenticator.razor.cs | InitialRecoveryCodesGenerated |
1196 | Passkeys.razor.cs | PasskeyAdded |
1197 | Passkeys.razor.cs | PasskeyAttestationFailed |
1198 | Passkeys.razor.cs | PasskeyAddFailed |
1199 | Passkeys.razor.cs | PasskeyDeleted |
1200 | Passkeys.razor.cs | PasskeyDeleteFailed |
1201 | RenamePasskey.razor.cs | PasskeyRenamed
1202 | RenamePasskey.razor.cs | PasskeyRenameFailed
1203 | Email.razor.cs | EmailChangeConfirmationSent |
1204 | Email.razor.cs | EmailVerificationSent |
1205 | Email.razor.cs | EmailPageUserNotLoaded |
1206 | ChangePassword.razor.cs | PasswordChangeFailed |
1207 | DeletePersonalData.razor.cs | IncorrectPasswordEntered |
1208 | DeletePersonalData.razor.cs | GardenChoiceRejected |
1209 | Disable2fa.razor.cs | Disable2faPageUserNotLoaded |
1210 | Disable2fa.razor.cs | Disable2faNotEnabled |
1211 | Disable2fa.razor.cs | Disable2faFailed |
1212 | ResetAuthenticator.razor.cs | ResetAuthenticatorPageUserNotLoaded |
1213 | GenerateRecoveryCodes.razor.cs | TwoFactorNotEnabled |
1214 | GenerateRecoveryCodes.razor.cs | UserNotLoaded |
1215 | SetPassword.razor.cs | PasswordSet |
1216 | SetPassword.razor.cs | PasswordSetFailed |
1217 | SetPassword.razor.cs | SetPasswordPageUserNotLoaded |
1218 | ExternalLogins.razor.cs | ExternalLoginsPageUserNotLoaded |
1219 | ExternalLogins.razor.cs | ExternalLoginRemoved |
1220 | ExternalLogins.razor.cs | ExternalLoginRemoveFailed |
1221 | ExternalLogins.razor.cs | ExternalLoginAdded |
1222 | ExternalLogins.razor.cs | ExternalLoginAddFailed |
1223 | ExternalLogins.razor.cs | ExternalLoginInfoNotLoaded |
1224 | ExternalLogin.razor.cs | ExternalLoginRemoteError |
1225 | ExternalLogin.razor.cs | ExternalLoginInfoNotLoaded |
1226 | ExternalLogin.razor.cs | ExternalLoginAccountLockedOut |
1227 | ExternalLogin.razor.cs | ExternalLoginUserCreationFailed |
1228 | ExternalLogin.razor.cs | ExternalLoginAddLoginFailed |
1229 | ForgotPassword.razor.cs | PasswordResetLinkRequested |
1230 | ResetPassword.razor.cs | PasswordReset |
1231 | ResetPassword.razor.cs | PasswordResetFailed |
1232 | ResetPassword.razor.cs | PasswordResetUserNotFound |
1233 | ResendEmailConfirmation.razor.cs | ConfirmationEmailResent |
1234 | ResendEmailConfirmation.razor.cs | ConfirmationResendUnknownEmail |
1235 | OnboardingWelcomePage.razor.cs | RestorableGardensLoadFailed |
1236 | OnboardingWelcomePage.razor.cs | SandboxCreationFailed |
1237 | OnboardingWelcomePage.razor.cs | SandboxUserNotResolved |
1238 | OnboardingCheckoutPage.razor.cs | DraftPriceRecalculationFailed |
1239 | OnboardingCheckoutPage.razor.cs | PaymentProvisioningRejected |
1240 | GardenAccessManagementPage.razor.cs | GardenAccessDenied |
1241 | InviteAcceptancePage.razor.cs | InvitationAcceptFailed |
1242 | OnboardingGate.razor.cs | RedirectedToOnboarding |
1243 | OnboardingGate.razor.cs | OnboardingGateUserNotResolved |
1244 | AdminNavMenu.razor.cs | UnseenExportJobCountFailed |
1245 | GardenVolumeDiscountTable.razor.cs | VolumeDiscountTiersLoadFailed |
1246 | PricingMatrixTable.razor.cs | PricingTiersLoadFailed |
1247 | PricingCalculator.razor.cs | PriceCalculationFailed |
1248 | RestoreFromBackupChoice.razor.cs | BackupFileReadFailed |
1249 | RestoreFromBackupChoice.razor.cs | BackupFileTooLarge |
1250 | InvitationLinkCard.razor.cs | InvitationLinkCopyFailed |
1251 | InvitationLinkCard.razor.cs | InvitationQrRenderFailed |
1252 | GardenInvitationForm.razor.cs | InvitationSubmitFailed |
1253 | BasePriceMatrixEditor.razor.cs | TierPriceUpdateUnexpectedFailure |
1254 | BasePriceMatrixEditor.razor.cs | TierPriceLoadFailed |
1255 | VolumeDiscountEditor.razor.cs | VolumeDiscountLoadFailed |
1256 | VolumeDiscountEditor.razor.cs | VolumeDiscountResetFailed |
1257 | AddOnEditor.razor.cs | AddOnOperationFailed |
1258 | JitElevationPolicyEditor.razor.cs | JitPolicyLoadFailed |
1259 | JitElevationPolicyEditor.razor.cs | JitPolicySaveUnexpectedFailure |
1260 | ReAuthenticationPolicyEditor.razor.cs | ReAuthPolicyLoadFailed |
1261 | ReAuthenticationPolicyEditor.razor.cs | ReAuthPolicySaveUnexpectedFailure |
1262 | ReAuthFailureTrackerEditor.razor.cs | ReAuthFailureTrackerPolicyLoadFailed |
1263 | ReAuthFailureTrackerEditor.razor.cs | ReAuthFailureTrackerPolicySaveUnexpectedFailure |
1264 | AdminApiRateLimitEditor.razor.cs | AdminApiRateLimitPolicyLoadFailed |
1265 | AdminApiRateLimitEditor.razor.cs | AdminApiRateLimitPolicySaveUnexpectedFailure |
1266 | LoginRateLimitEditor.razor.cs | LoginRateLimitPolicyLoadFailed |
1267 | LoginRateLimitEditor.razor.cs | LoginRateLimitPolicySaveUnexpectedFailure |
1268 | AuditLogExportJobPolicyEditor.razor.cs | ExportJobPolicyLoadFailed |
1269 | AuditLogExportJobPolicyEditor.razor.cs | ExportJobPolicySaveUnexpectedFailure |
