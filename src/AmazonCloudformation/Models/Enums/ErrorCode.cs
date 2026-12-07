using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Reserved for use by the CloudFormation CLI.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode NotUpdatable = new("NotUpdatable");

    public static readonly ErrorCode InvalidRequest = new("InvalidRequest");

    public static readonly ErrorCode AccessDenied = new("AccessDenied");

    public static readonly ErrorCode InvalidCredentials = new("InvalidCredentials");

    public static readonly ErrorCode AlreadyExists = new("AlreadyExists");

    public static readonly ErrorCode NotFound = new("NotFound");

    public static readonly ErrorCode ResourceConflict = new("ResourceConflict");

    public static readonly ErrorCode Throttling = new("Throttling");

    public static readonly ErrorCode ServiceLimitExceeded = new("ServiceLimitExceeded");

    public static readonly ErrorCode NotStabilized = new("NotStabilized");

    public static readonly ErrorCode GeneralServiceException = new("GeneralServiceException");

    public static readonly ErrorCode ServiceInternalError = new("ServiceInternalError");

    public static readonly ErrorCode NetworkFailure = new("NetworkFailure");

    public static readonly ErrorCode InternalFailure = new("InternalFailure");

    public static readonly ErrorCode InvalidTypeConfiguration = new("InvalidTypeConfiguration");

    public static readonly ErrorCode HandlerInternalFailure = new("HandlerInternalFailure");

    public static readonly ErrorCode NonCompliant = new("NonCompliant");

    public static readonly ErrorCode Unknown = new("Unknown");

    public static readonly ErrorCode UnsupportedTarget = new("UnsupportedTarget");

    public TResult Match<TResult>(Func<TResult> onNotUpdatable,
        Func<TResult> onInvalidRequest,
        Func<TResult> onAccessDenied,
        Func<TResult> onInvalidCredentials,
        Func<TResult> onAlreadyExists,
        Func<TResult> onNotFound,
        Func<TResult> onResourceConflict,
        Func<TResult> onThrottling,
        Func<TResult> onServiceLimitExceeded,
        Func<TResult> onNotStabilized,
        Func<TResult> onGeneralServiceException,
        Func<TResult> onServiceInternalError,
        Func<TResult> onNetworkFailure,
        Func<TResult> onInternalFailure,
        Func<TResult> onInvalidTypeConfiguration,
        Func<TResult> onHandlerInternalFailure,
        Func<TResult> onNonCompliant,
        Func<TResult> onUnknown,
        Func<TResult> onUnsupportedTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotUpdatable => onNotUpdatable(),
            _ when this == InvalidRequest => onInvalidRequest(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == InvalidCredentials => onInvalidCredentials(),
            _ when this == AlreadyExists => onAlreadyExists(),
            _ when this == NotFound => onNotFound(),
            _ when this == ResourceConflict => onResourceConflict(),
            _ when this == Throttling => onThrottling(),
            _ when this == ServiceLimitExceeded => onServiceLimitExceeded(),
            _ when this == NotStabilized => onNotStabilized(),
            _ when this == GeneralServiceException => onGeneralServiceException(),
            _ when this == ServiceInternalError => onServiceInternalError(),
            _ when this == NetworkFailure => onNetworkFailure(),
            _ when this == InternalFailure => onInternalFailure(),
            _ when this == InvalidTypeConfiguration => onInvalidTypeConfiguration(),
            _ when this == HandlerInternalFailure => onHandlerInternalFailure(),
            _ when this == NonCompliant => onNonCompliant(),
            _ when this == Unknown => onUnknown(),
            _ when this == UnsupportedTarget => onUnsupportedTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotUpdatable,
        Action onInvalidRequest,
        Action onAccessDenied,
        Action onInvalidCredentials,
        Action onAlreadyExists,
        Action onNotFound,
        Action onResourceConflict,
        Action onThrottling,
        Action onServiceLimitExceeded,
        Action onNotStabilized,
        Action onGeneralServiceException,
        Action onServiceInternalError,
        Action onNetworkFailure,
        Action onInternalFailure,
        Action onInvalidTypeConfiguration,
        Action onHandlerInternalFailure,
        Action onNonCompliant,
        Action onUnknown,
        Action onUnsupportedTarget,
        Action<string> otherwise)
    {
        if (this == NotUpdatable) onNotUpdatable();
        else if (this == InvalidRequest) onInvalidRequest();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == InvalidCredentials) onInvalidCredentials();
        else if (this == AlreadyExists) onAlreadyExists();
        else if (this == NotFound) onNotFound();
        else if (this == ResourceConflict) onResourceConflict();
        else if (this == Throttling) onThrottling();
        else if (this == ServiceLimitExceeded) onServiceLimitExceeded();
        else if (this == NotStabilized) onNotStabilized();
        else if (this == GeneralServiceException) onGeneralServiceException();
        else if (this == ServiceInternalError) onServiceInternalError();
        else if (this == NetworkFailure) onNetworkFailure();
        else if (this == InternalFailure) onInternalFailure();
        else if (this == InvalidTypeConfiguration) onInvalidTypeConfiguration();
        else if (this == HandlerInternalFailure) onHandlerInternalFailure();
        else if (this == NonCompliant) onNonCompliant();
        else if (this == Unknown) onUnknown();
        else if (this == UnsupportedTarget) onUnsupportedTarget();
        else otherwise(Value);
    }
}
